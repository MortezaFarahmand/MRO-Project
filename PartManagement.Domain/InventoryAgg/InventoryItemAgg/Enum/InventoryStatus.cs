namespace PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum
{
    public enum InventoryStatus
    {
        InStock = 1,              // در انبار، قابل تخصیص/خروج
        Allocated = 2,            // رزرو برای WO / درخواست (هنوز فیزیکی در انبار)
        Installed = 3,            // نصب روی هواپیما / تجهیز
        OutForRepair = 4,         // نزد شاپ / تعمیرکار
        Quarantined = 5,          // قرنطینه / رد بازرسی
        Scrapped = 6,             // اسقاط
        InTransit = 7,            // بین دو انبار یا در مسیر حمل
        ReservedBySupervisor = 8, // رزرو خاص
        Issued = 9,               // خارج شده برای مصرف/فروش/اجاره — هنوز نصب نشده
        Unknown = 10              // نامشخص / مغایرت انبارگردانی
    }
}
