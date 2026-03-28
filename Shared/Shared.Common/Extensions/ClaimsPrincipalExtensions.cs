using System.Security.Claims;

namespace Shared.Common.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));

            var claim =
                principal.FindFirst("userId") ??
                principal.FindFirst(ClaimTypes.NameIdentifier) ??
                principal.FindFirst("sub");

            if (claim != null && Guid.TryParse(claim.Value, out var userId))
                return userId;

            return Guid.Empty;
        }

        public static Guid GetStoreId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst("storeId");
            if (claim != null && Guid.TryParse(claim.Value, out var storeId))
                return storeId;

            return Guid.Empty;
        }

        public static Guid GetFranchiseeId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst("franchiseeId");
            if (claim != null && Guid.TryParse(claim.Value, out var franchiseeId))
                return franchiseeId;

            return Guid.Empty;
        }
    }
}
