namespace PartManagement.Configuration.Permissions
{
    public static class PartPermissions
    {
        //Part
        public const long ListPart = 100;
        public const long SearchPart = 101;
        public const long CreatePart = 102;
        public const long EditPart = 103;

        //Store
        public const long ListStore = 210;
        public const long SearchStore = 211;
        public const long CreateStore = 213;
        public const long EditStore = 214;

        //Stocktype
        public const long ListStockType = 220;
        public const long SearchStockType = 221;
        public const long CreateStockType = 222;
        public const long EditStockType = 223;

        //Equipmenttype
        public const long ListEquipmentType = 230;
        public const long SearchEquipmentType = 231;
        public const long CreateEquipmentType = 232;
        public const long EditEquipmentType = 233;

        //Inventory
        public const long IssueOverridePendingPutaway = 1001;
    }
}
