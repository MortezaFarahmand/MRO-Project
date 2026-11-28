namespace PartManagement.Domain.StockAgg.StoreAgg.Enum
{
    public enum CriterionEnforcement
    {
        Off = 0,        // اصلاً پیشنهاد/الزام نیست
        Suggested = 1,   // کاربر می‌تواند بعداً چیدمان کند
        Warning = 2,    // UI هشدار می‌دهد ولی بلاک نمی‌کند
        Mandatory = 3   // تا Putaway Confirm نشود، Issue/خروج مجاز نیست
    }

    public enum CriterionType
    {
        AtaChapter = 1,
        KeywordGroup = 2,
        StockType = 3,
        AircraftModel = 4,
        PartPhysical = 5,
        LocationKind = 6,
        EnvironmentalClass = 7,
        HazardClass = 8,
        ShelfLife = 9,
        EsdSensitive = 10
    }
}