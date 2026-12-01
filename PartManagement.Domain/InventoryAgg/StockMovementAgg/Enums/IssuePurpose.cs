
namespace PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums
{
    public enum IssuePurpose
    {
        General = 0,           // عمومی / نامشخص
        InstallOnAircraft = 1, // نصب روی هواپیما
        SendToShop = 2,        // ارسال به شاپ تعمیرات
        TransferOut = 3,       // شروع انتقال به انبار دیگر (گاهی با Transfer جدا)
        LeaseLoan = 4,         // اجاره / امانت به بیرون
        Sale = 5,              // فروش
        Consume = 6,           // مصرف consumable
        WorkOrder = 7,         // تحویل به WO بدون نصب فوری
        Other = 99
    }
}
