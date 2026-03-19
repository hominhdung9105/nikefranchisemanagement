using Shared.Common.Exceptions;

namespace Franchise.Domain.Exceptions;

public static class FranchiseErrors
{
    public static ApiException InvalidContract => new("Invalid contract payload.", 400, 1001);
    public static ApiException ContractNotSigned => new("Contract must be signed before continuing.", 400, 1002);
    public static ApiException FranchiseeNotFound => new("Franchisee not found.", 404, 1003);
    public static ApiException FranchiseApplicationNotFound => new("Franchise application not found.", 404, 1004);
    public static ApiException InvalidSiteInspection => new("Site inspection is invalid for current operation.", 400, 1005);
    public static ApiException InvalidPackageSelection => new("Package selection is invalid.", 400, 1006);

    public static ApiException ContractNotFoundById(Guid contractId)
    {
        return new ApiException($"Contract {contractId} not found.", 404, 1101);
    }

    public static ApiException FranchiseeNotFoundById(Guid franchiseeId)
    {
        return new ApiException($"Franchisee {franchiseeId} not found.", 404, 1102);
    }

    public static ApiException ApplicationNotFoundById(Guid applicationId)
    {
        return new ApiException($"Application {applicationId} not found.", 404, 1103);
    }
}
