namespace PartManagement.Domain.StockAgg.StoreAgg.Enum
{
    public enum CriterionEnforcement
    {
        Off = 0,
        Suggested = 1,
        Warning = 2,
        Mandatory = 3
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