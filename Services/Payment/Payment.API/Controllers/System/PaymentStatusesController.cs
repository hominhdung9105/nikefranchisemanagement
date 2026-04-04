using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Domain.Enums;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Payment.API.Controllers.System;

[ApiController]
[AllowAnonymous]
[Route("api/payments/statuses")]
public class PaymentStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            paymentMethods = EnumStatusExtensions.ToStatusOptions<PaymentMethod>(method => method switch
            {
                PaymentMethod.CreditCard => "Credit Card",
                PaymentMethod.BankTransfer => "Bank Transfer",
                _ => method.ToString()
            }),
            paymentStatuses = EnumStatusExtensions.ToStatusOptions<PaymentStatus>()
        }));

    [HttpGet("methods")]
    public IActionResult GetPaymentMethods()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<PaymentMethod>(method => method switch
            {
                PaymentMethod.CreditCard => "Credit Card",
                PaymentMethod.BankTransfer => "Bank Transfer",
                _ => method.ToString()
            })));

    [HttpGet("states")]
    public IActionResult GetPaymentStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<PaymentStatus>()));
}
