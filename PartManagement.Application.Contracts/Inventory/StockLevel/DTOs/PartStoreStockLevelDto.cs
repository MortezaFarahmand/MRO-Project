namespace PartManagement.Application.Contracts.Inventory.StockLevel.DTOs
{
    public class PartStoreStockLevelDto
    {
        public long Id { get; set; }
        public long OrganizationId { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public decimal MinQuantity { get; set; }
        public decimal? MaxQuantity { get; set; }
        public decimal? ReorderQuantity { get; set; }
        public decimal OnHandQuantity { get; set; }
        public bool IsActive { get; set; }
    }
}
