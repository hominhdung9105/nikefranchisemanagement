namespace Reporting.Application.Features.Common.Dtos;

public class ManagerDashboardDto
{
    public int     MonthsBack       { get; set; }
    public decimal RevenueToday     { get; set; }
    public decimal RevenueThisWeek  { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public int     TotalOrdersToday { get; set; }

    public List<LowStockProductDto>   LowStockProducts { get; set; } = new();
    public List<PendingDeliveryPODto> PendingPOs       { get; set; } = new();
    public List<RecentOrderDto>       RecentOrders     { get; set; } = new();
}

public class LowStockProductDto
{
    public Guid   ProductVariantId  { get; set; }
    public string ProductName       { get; set; } = string.Empty;
    public string SKU               { get; set; } = string.Empty;
    public int    Quantity          { get; set; }
    public int    LowStockThreshold { get; set; }
}

public class PendingDeliveryPODto
{
    public Guid      PurchaseOrderId { get; set; }
    public string    Code            { get; set; } = string.Empty;
    public string    Status          { get; set; } = string.Empty;
    public decimal   TotalAmount     { get; set; }
    public DateTime? ShippedAt       { get; set; }
}

public class RecentOrderDto
{
    public Guid     OrderId     { get; set; }
    public string   OrderCode   { get; set; } = string.Empty;
    public decimal  TotalAmount { get; set; }
    public DateTime CreatedAt   { get; set; }
}
