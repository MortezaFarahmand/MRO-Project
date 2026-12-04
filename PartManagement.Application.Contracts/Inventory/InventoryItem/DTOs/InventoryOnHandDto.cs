using System;

namespace PartManagement.Application.Contracts.Inventory.InventoryItem.Queries
{
    public class InventoryOnHandDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public string? PartNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? BatchNumber { get; set; }
        public decimal Quantity { get; set; }
        public long? StoreId { get; set; }
        public string? StoreName { get; set; }
        public long? ZoneId { get; set; }
        public string? Status { get; set; }
        public bool NeedsPutaway { get; set; }
        public long? AircraftId { get; set; }
        public long? OwnerOrganizationId { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
    }
}