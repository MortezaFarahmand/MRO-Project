namespace PartManagement.Domain.InventoryAgg.ScrapAgg.Enums
{
    public enum StockScrapReason
    {
        BeyondRepair = 1,   // غیرقابل تعمیر"
        Damaged = 2,    // آسیب‌دیده
        Expired = 3,    // منقضی
        Obsolete = 4,   // منسوخ
        LostInProcess = 5,
        QualityReject = 6,
        Other = 99
    }
}
