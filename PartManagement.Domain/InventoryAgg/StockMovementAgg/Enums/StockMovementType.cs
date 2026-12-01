
namespace PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums
{
    public enum StockMovementType
    {
        Receipt = 1,        // ورود به کنترل انبار (خرید، برگشت شاپ، …)
        Issue = 2,          // خروج از انبار (هدف جدا ثبت می‌شود)
        Transfer = 3,       // انتقال بین Storeها
        Adjustment = 4,     // اصلاح تعداد / انبارگردانی
        ReturnToStock = 5,  // برگشت به موجودی قابل استفاده
        Scrap = 6,          // اسقاط
        Quarantine = 7,     // رفتن به قرنطینه
        Putaway = 8         // چیدمان داخل همان انبار
    }
}
