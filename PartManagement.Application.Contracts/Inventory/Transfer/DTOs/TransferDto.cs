using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Transfer.DTOs
{
    public class TransferDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long FromStoreId { get; set; }
        public long ToStoreId { get; set; }
        public StockTransferStatus Status { get; set; }
        public string StatusTitle { get; set; }
        public string Note { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? ReceivedAt { get; set; }
        public List<TransferLineDto> Lines { get; set; }
    }
}
