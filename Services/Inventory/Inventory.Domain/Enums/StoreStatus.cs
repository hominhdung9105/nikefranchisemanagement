namespace Inventory.Domain.Enums
{
    /// <summary>
    /// Giai đoạn của cửa hàng trong vòng đời franchise
    /// Valid transitions: Construction→Finishing→Inspection→Operational, Operational→Suspended→Operational, Operational/Suspended→Closed
    /// </summary>
    public enum StoreStatus : byte
    {
        /// <summary>Đang thi công, hoàn thiện cơ sở vật chất</summary>
        Construction = 1,

        /// <summary>Hoàn thiện nội thất, trang trí, setup POS</summary>
        Finishing = 2,

        /// <summary>Kiểm tra, nghiệm thu trước khi khai trương</summary>
        Inspection = 3,

        /// <summary>Đang hoạt động bình thường</summary>
        Operational = 4,

        /// <summary>Tạm ngưng hoạt động</summary>
        Suspended = 5,

        /// <summary>Đã đóng cửa vĩnh viễn</summary>
        Closed = 6
    }
}
