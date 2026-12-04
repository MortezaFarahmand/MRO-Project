using System;
using System.Collections.Generic;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Scrap.DTOs
{
    public class ScrapDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long StoreId { get; set; }
        public StockScrapStatus Status { get; set; }
        public string? StatusTitle { get; set; }
        public StockScrapReason Reason { get; set; }
        public string? ReasonTitle { get; set; }
        public string? Note { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public List<ScrapLineDto> Lines { get; set; }
    }

    
}