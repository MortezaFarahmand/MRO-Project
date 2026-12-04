namespace PartManagement.Application.Contracts.Inventory.InventoryItem.Queries
{
    public interface IInventoryItemQuery
    {
        List<InventoryOnHandDto> SearchOnHand(InventoryOnHandQueryModel query);
        InventoryOnHandDto GetOnHandItem(long inventoryItemId);

        InventoryItemProfileDto GetProfile(long inventoryItemId);
        InventoryItemProfileDto FindProfile(InventoryItemProfileQueryModel query);
    }
}