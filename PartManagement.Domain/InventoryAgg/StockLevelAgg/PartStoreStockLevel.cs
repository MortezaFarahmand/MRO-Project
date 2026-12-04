using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.StockLevelAgg
{
    public class PartStoreStockLevel : EntityBase
    {
        public long OrganizationId { get; private set; }
        public long PartId { get; private set; }
        public long StoreId { get; private set; }
        public decimal MinQuantity { get; private set; }
        public decimal? MaxQuantity { get; private set; }
        public decimal? ReorderQuantity { get; private set; }
        public bool IsActive { get; private set; }

        protected PartStoreStockLevel() { }

        public static PartStoreStockLevel Create(
            long organizationId,
            long partId,
            long storeId,
            decimal minQuantity,
            decimal? maxQuantity,
            decimal? reorderQuantity,
            long? createdBy)
        {
            Validate(minQuantity, maxQuantity, reorderQuantity);

            return new PartStoreStockLevel
            {
                OrganizationId = organizationId,
                PartId = partId,
                StoreId = storeId,
                MinQuantity = minQuantity,
                MaxQuantity = maxQuantity,
                ReorderQuantity = reorderQuantity,
                IsActive = true,
                CreationDate = DateTime.UtcNow,
                CreatedBy = createdBy
            };
        }

        public void Edit(decimal minQuantity, decimal? maxQuantity, decimal? reorderQuantity, long? userId)
        {
            Validate(minQuantity, maxQuantity, reorderQuantity);
            MinQuantity = minQuantity;
            MaxQuantity = maxQuantity;
            ReorderQuantity = reorderQuantity;
            IsActive = true;
            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = userId;
        }

        public void Deactivate(long? userId)
        {
            IsActive = false;
            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = userId;
        }

        private static void Validate(decimal minQuantity, decimal? maxQuantity, decimal? reorderQuantity)
        {
            if (minQuantity < 0)
                throw new InvalidOperationException("حداقل موجودی نمی‌تواند منفی باشد.");

            if (maxQuantity.HasValue && maxQuantity.Value < minQuantity)
                throw new InvalidOperationException("حداکثر موجودی از حداقل کمتر است.");

            if (reorderQuantity.HasValue && reorderQuantity.Value < 0)
                throw new InvalidOperationException("مقدار سفارش مجدد نمی‌تواند منفی باشد.");
        }
    }
}
