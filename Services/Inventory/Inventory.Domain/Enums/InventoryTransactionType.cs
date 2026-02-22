namespace Inventory.Domain.Enums
{
    public enum InventoryTransactionType : byte
    {
        Import = 1,      // Nhập kho
        Export = 2,      // Xuất kho
        Adjustment = 3,  // Điều chỉnh thủ công
        Reserve = 4,     // Đặt giữ hàng (khi tạo Order)
        Release = 5      // Giải phóng hàng giữ (khi hủy Order)
    }
}
