using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Order.API.Controllers.System;

[ApiController]
[AllowAnonymous]
[Route("api/orders/statuses")]
public class OrderStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            orderStatuses = EnumStatusExtensions.ToStatusOptions<OrderStatus>(),
            orderTypes = EnumStatusExtensions.ToStatusOptions<OrderType>(type => type switch
            {
                OrderType.InStore => "In Store",
                _ => type.ToString()
            }),
            paymentMethods = EnumStatusExtensions.ToStatusOptions<PaymentMethod>(method => method switch
            {
                PaymentMethod.CreditCard => "Credit Card",
                PaymentMethod.BankTransfer => "Bank Transfer",
                _ => method.ToString()
            }),
            paymentStatuses = EnumStatusExtensions.ToStatusOptions<PaymentStatus>()
        }));

    [HttpGet("orders")]
    public IActionResult GetOrderStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<OrderStatus>()));

    [HttpGet("types")]
    public IActionResult GetOrderTypes()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<OrderType>(type => type switch
            {
                OrderType.InStore => "In Store",
                _ => type.ToString()
            })));

    [HttpGet("payment-methods")]
    public IActionResult GetPaymentMethods()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<PaymentMethod>(method => method switch
            {
                PaymentMethod.CreditCard => "Credit Card",
                PaymentMethod.BankTransfer => "Bank Transfer",
                _ => method.ToString()
            })));

    [HttpGet("payment-statuses")]
    public IActionResult GetPaymentStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<PaymentStatus>()));
}
