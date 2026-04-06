namespace Shared.Common.Exceptions;

/// <summary>
/// Tập hợp TẤT CẢ mã lỗi của hệ thống.
/// Mỗi value có [ResponseErrorAttr(message, httpStatus, errorCode)].
/// Dùng: throw new ApiException(ResponseError.ContractNotFound);
/// </summary>
public enum ResponseError
{
    // ══════════════════════════════════════════════════════════════════════════
    // 1xxx — Auth / Token
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Authentication required.", 401, 1010)]
    Unauthorized,

    [ResponseErrorAttr("Invalid credentials.", 401, 1011)]
    InvalidCredentials,

    [ResponseErrorAttr("Token has expired.", 401, 1012)]
    TokenExpired,

    [ResponseErrorAttr("You do not have permission to perform this action.", 403, 1030)]
    Forbidden,

    // ══════════════════════════════════════════════════════════════════════════
    // 2xxx — Validation (400)
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Invalid JSON payload.", 400, 2000)]
    InvalidJsonFormat,

    [ResponseErrorAttr("Reject reason is required.", 400, 2001)]
    RejectReasonRequired,

    [ResponseErrorAttr("Signature data is required.", 400, 2002)]
    SignatureDataRequired,

    [ResponseErrorAttr("Admin review note is required.", 400, 2003)]
    AdminReviewNoteRequired,

    [ResponseErrorAttr("Contact method is required.", 400, 2004)]
    ContactMethodRequired,

    [ResponseErrorAttr("Summary is required.", 400, 2005)]
    SummaryRequired,

    [ResponseErrorAttr("Appointment date must be in the future.", 400, 2006)]
    AppointmentDateMustBeFuture,

    [ResponseErrorAttr("PackageId is required.", 400, 2007)]
    PackageIdRequired,

    [ResponseErrorAttr("ProposedRoyaltyRate must be between 5 and 20.", 400, 2008)]
    InvalidRoyaltyRate,

    [ResponseErrorAttr("ProposedDurationMonths must be greater than 0.", 400, 2009)]
    InvalidDurationMonths,

    [ResponseErrorAttr("Role must be either 'Manager' or 'Staff'.", 400, 2010)]
    InvalidStaffRole,

    [ResponseErrorAttr("Purchase order items cannot be empty.", 400, 2011)]
    PurchaseOrderItemsEmpty,

    [ResponseErrorAttr("Requested quantity must be greater than 0.", 400, 2012)]
    InvalidItemQuantity,

    [ResponseErrorAttr("Area must be greater than 0.", 400, 2013)]
    AreaMustBePositive,

    [ResponseErrorAttr("Inspection images must not be empty.", 400, 2014)]
    ImagesRequired,

    [ResponseErrorAttr("AddressLine, City, and Region are required.", 400, 2015)]
    AddressFieldsRequired,

    [ResponseErrorAttr("Signed PDF file is required.", 400, 2016)]
    SignedPdfRequired,

    [ResponseErrorAttr("Only PDF files are allowed.", 400, 2017)]
    OnlyPdfAllowed,

    [ResponseErrorAttr("Cannot deactivate yourself.", 400, 2018)]
    CannotDeactivateYourself,

    [ResponseErrorAttr("FranchiseeId is required.", 400, 2019)]
    FranchiseeIdRequired,

    [ResponseErrorAttr("ReferenceId is required.", 400, 2020)]
    ReferenceIdRequired,

    [ResponseErrorAttr("Period is required.", 400, 2021)]
    PeriodRequired,

    [ResponseErrorAttr("Royalty fee must be greater than 0.", 400, 2022)]
    RoyaltyFeeMustBePositive,

    [ResponseErrorAttr("Validation failed for the request payload.", 400, 2023)]
    ValidationFailed,

    [ResponseErrorAttr("StoreIds cannot be empty.", 400, 2024)]
    StoreIdsRequired,

    [ResponseErrorAttr("File is required.", 400, 2025)]
    FileRequired,

    [ResponseErrorAttr("Files are required.", 400, 2026)]
    FilesRequired,

    [ResponseErrorAttr("Only image files are allowed.", 400, 2027)]
    OnlyImageAllowed,

    [ResponseErrorAttr("File size exceeds the maximum allowed limit.", 400, 2028)]
    FileTooLarge,

    [ResponseErrorAttr("No valid files were uploaded.", 400, 2029)]
    NoValidFilesUploaded,

    [ResponseErrorAttr("Order items cannot be empty.", 400, 2030)]
    OrderItemsEmpty,

    [ResponseErrorAttr("Period must be 'month' or in 'yyyy-MM' format.", 400, 2031)]
    InvalidPeriodFormat,

    [ResponseErrorAttr("StaffId is required.", 400, 2032)]
    StaffIdRequired,

    [ResponseErrorAttr("Route ID does not match payload ID.", 400, 2033)]
    IdMismatch,

    [ResponseErrorAttr("Months must be between 1 and 24.", 400, 2034)]
    InvalidMonthsRange,

    [ResponseErrorAttr("Vui lòng chọn Vùng mong muốn (PreferredRegion).", 400, 2035)]
    PreferredRegionRequired,

    [ResponseErrorAttr("Vốn đầu tư dự kiến của bạn không đủ đáp ứng bất kỳ gói nhượng quyền nào hiện tại của hệ thống. Vui lòng tăng vốn đầu tư.", 400, 2036)]
    InsufficientExpectedCapital,

    [ResponseErrorAttr("Shift end time must be later than start time.", 400, 2037)]
    InvalidShiftTimeRange,

    [ResponseErrorAttr("Uploaded PDF does not match the issued contract document.", 400, 2038)]
    SignedPdfVerificationFailed,

    [ResponseErrorAttr("Email does not match the recipient of this contract.", 400, 2039)]
    ContractSigningEmailMismatch,

    [ResponseErrorAttr("OTP is invalid.", 400, 2040)]
    ContractSigningOtpInvalid,

    [ResponseErrorAttr("OTP has expired or is no longer valid.", 400, 2041)]
    ContractSigningOtpExpired,

    [ResponseErrorAttr("OTP verification is required before signing this contract.", 401, 2042)]
    ContractSigningVerificationRequired,

    // ══════════════════════════════════════════════════════════════════════════
    // 3xxx — 403 Forbidden (Ownership)
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Contract does not belong to this franchisee.", 403, 3001)]
    ContractNotBelongToFranchisee,

    [ResponseErrorAttr("Application does not belong to the current consultant.", 403, 3002)]
    ApplicationNotBelongToConsultant,

    [ResponseErrorAttr("Store does not belong to the current franchisee.", 403, 3003)]
    StoreNotBelongToFranchisee,

    [ResponseErrorAttr("User does not belong to franchisee's staff.", 403, 3004)]
    UserNotFranchiseeStaff,

    [ResponseErrorAttr("Staff does not belong to the manager's store.", 403, 3005)]
    StaffNotInStore,

    [ResponseErrorAttr("Store is not assigned to the current inspector.", 403, 3006)]
    StoreNotAssignedToInspector,

    // ══════════════════════════════════════════════════════════════════════════
    // 4xxx — 404 Not Found
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Contract not found.", 404, 4001)]
    ContractNotFound,

    [ResponseErrorAttr("Franchise application not found.", 404, 4002)]
    ApplicationNotFound,

    [ResponseErrorAttr("Franchisee not found.", 404, 4003)]
    FranchiseeNotFound,

    [ResponseErrorAttr("Package selection not found for this application.", 404, 4004)]
    PackageSelectionNotFound,

    [ResponseErrorAttr("Site inspection not found.", 404, 4005)]
    SiteInspectionNotFound,

    [ResponseErrorAttr("Package not found.", 404, 4006)]
    PackageNotFound,

    [ResponseErrorAttr("Contract file URL not found.", 404, 4007)]
    ContractFileUrlNotFound,

    [ResponseErrorAttr("Purchase order not found.", 404, 4008)]
    PurchaseOrderNotFound,

    [ResponseErrorAttr("No stores found for franchisee.", 404, 4009)]
    NoStoresFound,

    [ResponseErrorAttr("Product variant not found in catalog.", 404, 4010)]
    ProductVariantNotFoundInCatalog,

    [ResponseErrorAttr("Payment not found.", 404, 4011)]
    PaymentNotFound,

    [ResponseErrorAttr("Category not found.", 404, 4012)]
    CategoryNotFound,

    [ResponseErrorAttr("Product not found.", 404, 4013)]
    ProductNotFound,

    [ResponseErrorAttr("Product variant not found.", 404, 4014)]
    ProductVariantNotFound,

    [ResponseErrorAttr("Product image not found.", 404, 4015)]
    ProductImageNotFound,

    [ResponseErrorAttr("Construction progress record not found.", 404, 4016)]
    ConstructionProgressNotFound,

    [ResponseErrorAttr("Shift not found.", 404, 4017)]
    ShiftNotFound,

    // ══════════════════════════════════════════════════════════════════════════
    // 5xxx — 409 Conflict / Wrong Status
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Email already exists.", 409, 5001)]
    EmailAlreadyExists,

    [ResponseErrorAttr("Contract must be in 'Sent' status to proceed.", 409, 5002)]
    ContractNotInSentStatus,

    [ResponseErrorAttr("Contract must be in 'FranchiseeSigned' status before admin can sign.", 409, 5003)]
    ContractNotInFranchiseeSignedStatus,

    [ResponseErrorAttr("Application is not in 'Submitted' status. Cannot approve.", 409, 5004)]
    ApplicationNotSubmitted,

    [ResponseErrorAttr("Application is not in 'Submitted' status. Cannot reject.", 409, 5005)]
    ApplicationNotSubmittedForRejection,

    [ResponseErrorAttr("Application is not in 'ApprovedApplication' status. Cannot assign.", 409, 5006)]
    ApplicationNotApprovedForAssignment,

    [ResponseErrorAttr("Application is not in 'Assigned' status. Cannot create consultation log.", 409, 5007)]
    ApplicationNotAssigned,

    [ResponseErrorAttr("Application is not in 'AppointmentScheduled' status. Cannot submit site inspection.", 409, 5008)]
    ApplicationNotAppointmentScheduled,

    [ResponseErrorAttr("Application is not in 'SurveyApproved' status. Cannot select package.", 409, 5009)]
    ApplicationNotSurveyApproved,

    [ResponseErrorAttr("Site inspection is not in 'Pending' status.", 409, 5010)]
    SiteInspectionNotPending,

    [ResponseErrorAttr("SiteInspection already exists for this application.", 409, 5011)]
    SiteInspectionAlreadyExists,

    [ResponseErrorAttr("PackageSelection already exists for this application.", 409, 5012)]
    PackageSelectionAlreadyExists,

    [ResponseErrorAttr("Application already has a consultant assigned.", 409, 5013)]
    ConsultantAlreadyAssigned,

    [ResponseErrorAttr("Franchisee is not Active.", 409, 5014)]
    FranchiseeNotActive,

    [ResponseErrorAttr("Franchisee already has an active contract.", 409, 5015)]
    FranchiseeActiveContractExists,

    [ResponseErrorAttr("Package is not active.", 409, 5016)]
    PackageNotActive,

    [ResponseErrorAttr("Hợp đồng đang ở trạng thái FranchiseeSigned. Không thể tải lên lại.", 409, 5017)]
    ContractAlreadySigned,

    [ResponseErrorAttr("Hợp đồng không ở trạng thái Sent. Không thể tải lên file mới.", 409, 5018)]
    ContractInvalidStatusForUpload,

    [ResponseErrorAttr("Contract must be in 'FullySigned' status before it can be terminated.", 409, 5019)]
    ContractNotInFullySignedStatus,

    [ResponseErrorAttr("Product code already exists.", 409, 5020)]
    ProductCodeAlreadyExists,

    [ResponseErrorAttr("Product variant SKU already exists.", 409, 5021)]
    ProductVariantSkuAlreadyExists,

    [ResponseErrorAttr("Consultant profile not found or inactive.", 409, 5022)]
    ConsultantProfileNotFound,

    [ResponseErrorAttr("Application region does not match consultant's region.", 409, 5023)]
    RegionMismatch,

    [ResponseErrorAttr("Consultant has reached the maximum allowed active applications.", 409, 5024)]
    MaximumActiveApplicationsReached,

    [ResponseErrorAttr("Shift overlaps with an existing assignment for this staff.", 409, 5025)]
    ShiftOverlap,

    // ══════════════════════════════════════════════════════════════════════════
    // 6xxx — 422 Unprocessable Entity (Business Rule Violations)
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Site area is smaller than the package's minimum required area.", 422, 6001)]
    AreaBelowPackageMinimum,

    // ══════════════════════════════════════════════════════════════════════════
    // 7xxx — 5xx Server / External Service
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("An unexpected error occurred.", 500, 7000)]
    InternalError,

    [ResponseErrorAttr("Contract update failed. Please try again.", 500, 7001)]
    ContractUpdateFailed,

    [ResponseErrorAttr("File upload failed. Please try again.", 502, 7002)]
    UploadFailed,

    [ResponseErrorAttr("Failed to create staff account.", 502, 7003)]
    StaffCreationFailed,

    [ResponseErrorAttr("Failed to toggle user status.", 502, 7004)]
    StaffToggleFailed,

    [ResponseErrorAttr("Failed to assign consultant.", 502, 7005)]
    AssignConsultantFailed,

    [ResponseErrorAttr("Cloudinary is not configured.", 500, 7006)]
    CloudinaryNotConfigured,

    // ══════════════════════════════════════════════════════════════════════════
    // 8xxx — IAM: Authentication / Users / Roles
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Invalid username or password.", 401, 8001)]
    InvalidAccount,

    [ResponseErrorAttr("Invalid or expired refresh token.", 401, 8002)]
    InvalidRefreshToken,

    [ResponseErrorAttr("Account is locked. Please try again later.", 403, 8003)]
    AccountLocked,

    [ResponseErrorAttr("Account is inactive.", 403, 8004)]
    AccountInactive,

    [ResponseErrorAttr("User not found.", 404, 8010)]
    UserNotFound,

    [ResponseErrorAttr("User already exists.", 409, 8011)]
    UserAlreadyExists,

    [ResponseErrorAttr("Role not found.", 404, 8020)]
    RoleNotFound,

    [ResponseErrorAttr("Current password is incorrect.", 400, 8030)]
    InvalidCurrentPassword,

    [ResponseErrorAttr("New password must be different from current password.", 400, 8031)]
    NewPasswordSameAsOld,

    [ResponseErrorAttr("Password must be at least 8 characters, contain uppercase and a digit.", 400, 8032)]
    InvalidPasswordPolicy,

    [ResponseErrorAttr("OTP is invalid.", 400, 8033)]
    EmailOtpInvalid,

    [ResponseErrorAttr("OTP has expired or is no longer valid.", 400, 8034)]
    EmailOtpExpired,

    // ══════════════════════════════════════════════════════════════════════════
    // 9xxx — Inventory: Store management
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Store not found.", 404, 9001)]
    StoreNotFound,

    [ResponseErrorAttr("A store already exists for this contract.", 409, 9002)]
    ContractAlreadyHasStore,

    [ResponseErrorAttr("Invalid store status transition.", 409, 9003)]
    InvalidStoreStatusTransition,

    [ResponseErrorAttr("Store does not belong to the specified franchisee.", 403, 9004)]
    StoreOwnershipInvalid,

    // ══════════════════════════════════════════════════════════════════════════
    // 10xxx — Inventory: Stock management
    // ══════════════════════════════════════════════════════════════════════════

    [ResponseErrorAttr("Stock items list cannot be empty.", 400, 10001)]
    StockItemsEmpty,

    [ResponseErrorAttr("All item quantities must be greater than 0.", 400, 10002)]
    StockItemQuantityInvalid,

    [ResponseErrorAttr("Product variant not found in this store.", 404, 10003)]
    InventoryVariantNotFound,

    [ResponseErrorAttr("Insufficient stock to fulfill the request.", 409, 10004)]
    InsufficientStock,

    [ResponseErrorAttr("Stock version conflict. Please refresh and retry.", 409, 10005)]
    StockVersionConflict,

    [ResponseErrorAttr("Store information is not available in your session yet. Please sign in again after your franchisee account and store have finished syncing.", 400, 10006)]
    FranchiseeStoreNotSynced,

    [ResponseErrorAttr("StoreId is required and cannot be empty.", 400, 10007)]
    StoreIdRequired,

    [ResponseErrorAttr("Order not found.", 404, 10008)]
    OrderNotFound,

    [ResponseErrorAttr("Order is not awaiting payment.", 409, 10009)]
    OrderNotAwaitingPayment,

    [ResponseErrorAttr("A payment record already exists for this order.", 409, 10010)]
    PaymentAlreadyExistsForOrder,

    [ResponseErrorAttr("Cash payment registration failed.", 502, 10011)]
    CashPaymentRegistrationFailed,
}

[AttributeUsage(AttributeTargets.Field)]
public class ResponseErrorAttr(string message, int httpStatus, int code) : Attribute
{
    public string Message  { get; } = message;
    public int HttpStatus  { get; } = httpStatus;
    public int Code        { get; } = code;
}

public static class ResponseErrorExtensions
{
    public static ResponseErrorAttr GetAttr(this ResponseError error)
    {
        var memberInfo = typeof(ResponseError).GetField(error.ToString())!;
        return (ResponseErrorAttr)Attribute.GetCustomAttribute(memberInfo, typeof(ResponseErrorAttr))!;
    }
}

