using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums;
using PartManagement.Domain.PartAgg;

namespace PartManagement.Domain.InventoryAgg.StockMovementAgg
{
    public class StockMovement : AggregateRoot
    {
        public string MovementNumber { get; private set; }     // شماره سند (خودکار یا دستی)
        public StockMovementType MovementType { get; private set; }

        public long PartId { get; private set; }
        public long? InventoryItemId { get; private set; }     // برای Serialized / Batch
        public long? FromStoreId { get; private set; }
        public long? ToStoreId { get; private set; }

        public decimal Quantity { get; private set; }
        public string? SerialNumber { get; private set; }
        public string? BatchNumber { get; private set; }

        public long? RelatedDocumentId { get; private set; }   // مثلاً WorkOrderId یا PurchaseOrderId
        public string? RelatedDocumentType { get; private set; } // "WorkOrder", "PurchaseOrder", ...

        public long? FromZoneId { get; private set; }
        public long? ToZoneId { get; private set; }

        public long? OrganizationId { get; private set; }
        public string? Note { get; private set; }
        public DateTime MovementDate { get; private set; }

        // Navigation
        public Part Part { get; private set; }

        private StockMovement() { }

        // ==================== Factory Methods ====================

        public static StockMovement CreateReceipt(
            string movementNumber,
            long partId,
            long toStoreId,
            decimal quantity,
            string serialNumber,
            string batchNumber,
            long? inventoryItemId,
            long? organizationId,
            long? relatedDocumentId,
            string relatedDocumentType,
            string note,
            long createdBy)
        {
            ValidateQuantity(quantity);

            return new StockMovement
            {
                MovementNumber = movementNumber,
                MovementType = StockMovementType.Receipt,
                PartId = partId,
                ToStoreId = toStoreId,
                Quantity = quantity,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant(),
                BatchNumber = batchNumber?.Trim().ToUpperInvariant(),
                InventoryItemId = inventoryItemId,
                OrganizationId = organizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType,
                Note = note,
                MovementDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public static StockMovement CreateIssue(
            string movementNumber,
            long partId,
            long fromStoreId,
            decimal quantity,
            string serialNumber,
            string batchNumber,
            long? inventoryItemId,
            long? organizationId,
            long? relatedDocumentId,
            string relatedDocumentType,
            string note,
            long createdBy)
        {
            ValidateQuantity(quantity);

            return new StockMovement
            {
                MovementNumber = movementNumber,
                MovementType = StockMovementType.Issue,
                PartId = partId,
                FromStoreId = fromStoreId,
                Quantity = quantity,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant(),
                BatchNumber = batchNumber?.Trim().ToUpperInvariant(),
                InventoryItemId = inventoryItemId,
                OrganizationId = organizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType,
                Note = note,
                MovementDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public static StockMovement CreateTransfer(
            string movementNumber,
            long partId,
            long fromStoreId,
            long toStoreId,
            decimal quantity,
            string serialNumber,
            string batchNumber,
            long? inventoryItemId,
            long? organizationId,
            long? relatedDocumentId, 
            string? relatedDocumentType,
            string note,
            long createdBy)
        {
            ValidateQuantity(quantity);

            if (fromStoreId == toStoreId)
                throw new DomainException("انبار مبدأ و مقصد نمی‌توانند یکسان باشند");

            return new StockMovement
            {
                MovementNumber = movementNumber,
                MovementType = StockMovementType.Transfer,
                PartId = partId,
                FromStoreId = fromStoreId,
                ToStoreId = toStoreId,
                Quantity = quantity,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant(),
                BatchNumber = batchNumber?.Trim().ToUpperInvariant(),
                InventoryItemId = inventoryItemId,
                OrganizationId = organizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType,
                Note = note,
                MovementDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public static StockMovement CreatePutaway(
            long organizationId,
            long storeId,
            long partId,
            long inventoryItemId,
            decimal quantity,
            string serialNumber,
            string batchNumber,
            long? fromZoneId,
            long toZoneId,
            long? relatedDocumentId,
            string note,
            long createdBy)
        {
            return new StockMovement
            {
                MovementNumber = $"PA-{DateTime.UtcNow:yyyyMMddHHmmss}",
                MovementType = StockMovementType.Putaway,
                PartId = partId,
                InventoryItemId = inventoryItemId,
                FromStoreId = storeId,
                ToStoreId = storeId,
                Quantity = quantity,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                BatchNumber = batchNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = "Putaway",
                FromZoneId = fromZoneId,
                ToZoneId = toZoneId,
                OrganizationId = organizationId,
                Note = string.IsNullOrWhiteSpace(note)
                    ? $"Putaway to zone {toZoneId}"
                    : note.Trim(),
                MovementDate = DateTime.UtcNow
                
            };
        }

        private static void ValidateQuantity(decimal quantity)
        {
            if (quantity <= 0)
                throw new DomainException("تعداد باید بزرگ‌تر از صفر باشد");
        }

        public static StockMovement CreateReturnToStock(
            string movementNumber, 
            long partId, 
            long v1, 
            decimal quantity, 
            string v2, 
            string v3, 
            long id, 
            long? ownerOrganizationId, 
            long? relatedDocumentId, 
            string relatedDocumentType, 
            string v4, 
            long v5)
        {
            ValidateQuantity(quantity);

            return new StockMovement
            {
                MovementNumber = movementNumber,
                MovementType = StockMovementType.ReturnToStock,
                PartId = partId,
                FromStoreId = v1,
                Quantity = quantity,
                SerialNumber = v2,
                BatchNumber = v3,
                InventoryItemId = id,
                OrganizationId = ownerOrganizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType,
                Note = v4,
                MovementDate = DateTime.UtcNow,
                CreatedBy = v5
            };
        }

        public static StockMovement CreateAdjustment(
            string movementNumber,
            long partId,
            long storeId,
            decimal quantityDelta,
            string serialNumber,
            string batchNumber,
            long? inventoryItemId,
            long? organizationId,
            long? relatedDocumentId,
            string relatedDocumentType,
            string note,
            long createdBy)
        {
            return new StockMovement
            {
                MovementNumber = movementNumber,
                PartId = partId,
                FromStoreId = storeId,
                Quantity = quantityDelta,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                BatchNumber = batchNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                InventoryItemId = inventoryItemId,
                OrganizationId = organizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType ?? "StockAdjustment",
                Note = note ?? string.Empty,
                MovementType = StockMovementType.Adjustment,
                MovementDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public static StockMovement CreateScrap(
            string movementNumber,
            long partId,
            long storeId,
            decimal quantity,
            string serialNumber,
            string batchNumber,
            long? inventoryItemId,
            long? organizationId,
            long? relatedDocumentId,
            string relatedDocumentType,
            string note,
            long createdBy)
        {
            return new StockMovement
            {
                MovementNumber = movementNumber,
                MovementType = StockMovementType.Scrap,
                PartId = partId,
                FromStoreId = storeId,
                Quantity = quantity,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                BatchNumber = batchNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                InventoryItemId = inventoryItemId,
                OrganizationId = organizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType ?? "StockScrap",
                Note = note ?? string.Empty,
                MovementDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public static StockMovement CreateQuarantine(
            string movementNumber,
            long partId,
            long storeId,
            decimal quantity,
            string serialNumber,
            string batchNumber,
            long? inventoryItemId,
            long? organizationId,
            long? relatedDocumentId,
            string relatedDocumentType,
            string note,
            long createdBy)
        {
            return new StockMovement
            {
                MovementNumber = movementNumber,
                MovementType = StockMovementType.Quarantine,
                PartId = partId,
                FromStoreId = storeId,
                Quantity = quantity,
                SerialNumber = serialNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                BatchNumber = batchNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                InventoryItemId = inventoryItemId,
                OrganizationId = organizationId,
                RelatedDocumentId = relatedDocumentId,
                RelatedDocumentType = relatedDocumentType ?? "Quarantine",
                Note = note ?? string.Empty,
                MovementDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }
    }
}
