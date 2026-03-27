using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Franchise.API.Controllers.System;

[ApiController]
[Route("api/franchise/statuses")]
public class FranchiseStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            applicationStatuses = EnumStatusExtensions.ToStatusOptions<ApplicationStatus>(),
            inspectionStatuses = EnumStatusExtensions.ToStatusOptions<InspectionStatus>(),
            franchiseeStatuses = EnumStatusExtensions.ToStatusOptions<FranchiseeStatus>(),
            contractStatuses = EnumStatusExtensions.ToStatusOptions<ContractStatus>()
        }));

    [HttpGet("applications")]
    public IActionResult GetApplicationStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<ApplicationStatus>()));

    [HttpGet("inspections")]
    public IActionResult GetInspectionStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<InspectionStatus>()));

    [HttpGet("franchisees")]
    public IActionResult GetFranchiseeStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<FranchiseeStatus>()));

    [HttpGet("contracts")]
    public IActionResult GetContractStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<ContractStatus>()));
}
