using Inventory.Domain.Enums;
using Shared.Common.Dtos;
using System;

namespace Inventory.Application.DTOs
{
    public class AdminStoreSearchRequest
    {
        public string? SearchTerm { get; set; }
        public StoreStatus? Status { get; set; }
        public Guid? FranchiseeId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
