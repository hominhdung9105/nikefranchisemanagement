using IAM.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace IAM.API.Controllers.System;

[ApiController]
[AllowAnonymous]
[Route("api/iam/statuses")]
public class IamStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            userStatuses = EnumStatusExtensions.ToStatusOptions<UserStatus>(),
            staffPositions = EnumStatusExtensions.ToStatusOptions<StaffPosition>(),
            emailOtpPurposes = EnumStatusExtensions.ToStatusOptions<EmailOtpPurpose>(purpose => purpose switch
            {
                EmailOtpPurpose.EmailVerification => "Email Verification",
                EmailOtpPurpose.PasswordReset => "Password Reset",
                _ => purpose.ToString()
            })
        }));

    [HttpGet("users")]
    public IActionResult GetUserStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<UserStatus>()));

    [HttpGet("staff-positions")]
    public IActionResult GetStaffPositions()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<StaffPosition>()));

    [HttpGet("email-otp-purposes")]
    public IActionResult GetEmailOtpPurposes()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<EmailOtpPurpose>(purpose => purpose switch
            {
                EmailOtpPurpose.EmailVerification => "Email Verification",
                EmailOtpPurpose.PasswordReset => "Password Reset",
                _ => purpose.ToString()
            })));
}
