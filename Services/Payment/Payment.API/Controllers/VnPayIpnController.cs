using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Payment.Application.Interface.Repositories;
using Payment.Application.Interface.Services;
using Payment.Application.Services;
using Payment.Domain.Enums;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/payments/vnpay")]
public class VnPayIpnController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _configuration;
    private readonly IOrderCompletionClient _orderCompletion;
    private readonly ILogger<VnPayIpnController> _logger;

    public VnPayIpnController(
        IUnitOfWork uow,
        IConfiguration configuration,
        IOrderCompletionClient orderCompletion,
        ILogger<VnPayIpnController> logger)
    {
        _uow = uow;
        _configuration = configuration;
        _orderCompletion = orderCompletion;
        _logger = logger;
    }

    [HttpPost("ipn")]
    [HttpGet("ipn")]
    public async Task<IActionResult> Ipn()
    {
        var dict = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var kv in Request.Query)
            dict[kv.Key] = kv.Value.ToString();
        if (Request.HasFormContentType)
        {
            foreach (var kv in Request.Form)
                dict[kv.Key] = kv.Value.ToString();
        }

        var secret = _configuration["VnPay:HashSecret"] ?? "";
        if (!VnPayUrlBuilder.ValidateSignature(dict, secret, out var txnRef, out var amountVnd100, out var responseCode))
        {
            _logger.LogWarning("VNPAY IPN invalid signature");
            return Content("{\"RspCode\":\"97\",\"Message\":\"Invalid signature\"}", "application/json");
        }

        if (string.IsNullOrEmpty(txnRef) || !Guid.TryParseExact(txnRef, "N", out var paymentId))
            return Content("{\"RspCode\":\"01\",\"Message\":\"Invalid txn\"}", "application/json");

        var payment = await _uow.Payments.GetByIdAsync(paymentId);
        if (payment == null)
            return Content("{\"RspCode\":\"01\",\"Message\":\"Payment not found\"}", "application/json");

        var expectedAmount = (long)(payment.Amount * 100m);
        if (amountVnd100 != expectedAmount)
        {
            _logger.LogWarning("VNPAY amount mismatch for payment {PaymentId}", paymentId);
            return Content("{\"RspCode\":\"04\",\"Message\":\"Invalid amount\"}", "application/json");
        }

        if (responseCode != "00")
        {
            payment.Status = PaymentStatus.Failed;
            await _uow.Payments.UpdateAsync(payment);
            await _uow.SaveChangesAsync();
            return Content("{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}", "application/json");
        }

        if (payment.Status == PaymentStatus.Paid)
            return Content("{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}", "application/json");

        var orderOk = await _orderCompletion.NotifyOrderPaidAsync(payment.OrderId);
        if (!orderOk)
        {
            _logger.LogError("Order completion failed for order {OrderId}", payment.OrderId);
            return StatusCode(500, "{\"RspCode\":\"99\",\"Message\":\"Order processing failed\"}");
        }

        dict.TryGetValue("vnp_TransactionNo", out var txnNo);
        payment.Status = PaymentStatus.Paid;
        payment.TransactionCode = string.IsNullOrEmpty(txnNo) ? txnRef : txnNo;
        payment.PaidAt = DateTime.UtcNow;
        await _uow.Payments.UpdateAsync(payment);
        await _uow.SaveChangesAsync();

        return Content("{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}", "application/json");
    }
}
