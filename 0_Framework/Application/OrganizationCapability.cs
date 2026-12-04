namespace _0_Framework.Application
{
    public enum OrganizationCapability
    {
        Stores = 1,
        Purchasing = 2,
        PartSales = 3,
        MroShop = 4,
        Camo = 5,
        Operator = 6,
        Cargo = 7,
        Tooling = 8,
        InventoryFinance = 9
    }

    public interface IOrganizationCapabilityChecker
    {
        bool CurrentHas(OrganizationCapability capability);
    }
}
