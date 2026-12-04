namespace PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum
{
    public enum StockAdjustmentReason
    {
        CycleCount = 1,      // انبارگردانی
        Found = 2,           // پیدا شدن اضافه
        Loss = 3,            // کسری / گم‌شده
        Damage = 4,
        DataCorrection = 5,  // اصلاح سیستم
        Other = 99
    }
}
