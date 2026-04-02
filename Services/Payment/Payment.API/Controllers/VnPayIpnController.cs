using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using Payment.Application.Features.Payments.Commands;
using Payment.API.Services;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/payments/vnpay")]
[AllowAnonymous]
public class VnPayIpnController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly PaymentOutboxDispatchService _dispatchService;
    private readonly ILogger<VnPayIpnController> _logger;

    public VnPayIpnController(
        IMediator mediator,
        PaymentOutboxDispatchService dispatchService,
        ILogger<VnPayIpnController> logger)
    {
        _mediator = mediator;
        _dispatchService = dispatchService;
        _logger = logger;
    }

    [HttpPost("ipn")]
    [HttpGet("ipn")]
    public async Task<IActionResult> Ipn()
    {
        var dict = await CollectPayloadAsync();
        var result = await _mediator.Send(new ProcessVnPayIpnCommand(dict));
        return new ContentResult
        {
            StatusCode = result.StatusCode,
            ContentType = result.ContentType,
            Content = result.Body
        };
    }

    [HttpPost("return")]
    [HttpGet("return")]
    public async Task<IActionResult> Return()
    {
        var dict = await CollectPayloadAsync();
        var result = await _mediator.Send(new ProcessVnPayIpnCommand(dict));

        if (dict.TryGetValue("vnp_ResponseCode", out var responseCode)
            && string.Equals(responseCode, "00", StringComparison.Ordinal))
        {
            try
            {
                await _dispatchService.DispatchPendingMessagesAsync(20, HttpContext.RequestAborted);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to eagerly dispatch payment outbox after VNPAY return.");
            }
        }

        if (dict.TryGetValue("redirect", out var redirectUrl)
            && !string.IsNullOrWhiteSpace(redirectUrl))
        {
            var redirectQuery = dict
                .Where(kv => kv.Key.StartsWith("vnp_", StringComparison.Ordinal))
                .ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.Ordinal);

            return Redirect(QueryHelpers.AddQueryString(redirectUrl, redirectQuery));
        }

        return new ContentResult
        {
            StatusCode = result.StatusCode,
            ContentType = result.ContentType,
            Content = result.Body
        };
    }

    private async Task<Dictionary<string, string>> CollectPayloadAsync()
    {
        var dict = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var kv in Request.Query)
            dict[kv.Key] = kv.Value.ToString();

        if (Request.HasFormContentType)
        {
            foreach (var kv in Request.Form)
                dict[kv.Key] = kv.Value.ToString();
        }

        return dict;
    }
}
