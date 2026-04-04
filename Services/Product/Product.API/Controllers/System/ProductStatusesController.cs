using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product.Domain.Enums;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Product.API.Controllers.System;

[ApiController]
[AllowAnonymous]
[Route("api/product/statuses")]
public class ProductStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            productStatuses = EnumStatusExtensions.ToStatusOptions<ProductStatus>(),
            productGenders = EnumStatusExtensions.ToStatusOptions<ProductGender>()
        }));

    [HttpGet("products")]
    public IActionResult GetProductStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<ProductStatus>()));

    [HttpGet("genders")]
    public IActionResult GetProductGenders()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<ProductGender>()));
}
