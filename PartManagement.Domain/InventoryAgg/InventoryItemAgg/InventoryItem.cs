using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg.Enum;
using PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums;
using PartManagement.Domain.PartAgg;

namespace PartManagement.Domain.InventoryAgg.InventoryItemAgg
{
    public class InventoryItem : AggregateRoot
    {
        public long PartId { get; private set; }
        public long? StoreId { get; private set; }
        public long? AircraftId { get; private set; }          // اگر نصب شده باشد

        public string? SerialNumber { get; private set; }       // برای Serialized
        public string? BatchNumber { get; private set; }        // برای Batch
        public string? LotNumber { get; private set; }

        public long? ZoneId { get; private set; }
        public bool NeedsPutaway { get; private set; }

        public decimal? Quantity { get; private set; }          // برای Consumable / Uncontrolled
        public InventoryStatus Status { get; private set; }

        public DateTime? ManufactureDate { get; private set; }
        public DateTime? ExpireDate { get; private set; }      // Shelf Life
        public DateTime? InstallDate { get; private set; }

        public decimal? FlightHoursAtInstall { get; private set; }
        public int? CyclesAtInstall { get; private set; }

        public string? Note { get; private set; }
        public long? OwnerOrganizationId { get; private set; }
        // ...
        public InspectionStatus InspectionStatus { get; private set; }
        public long? CurrentZoneId { get; private set; }

        public void SetInspectionStatus(InspectionStatus status) => InspectionStatus = status;
        public void MoveToZone(long? zoneId)
        {
            ZoneId = zoneId;
            CurrentZoneId = zoneId;
        }


        public Part Part { get; private set; }
        

        private InventoryItem() { }

        public static InventoryItem CreateSerialized(
            long partId,
            string serialNumber,
            long? storeId,
            long? ownerOrganizationId,
            DateTime? manufactureDate,
            DateTime? expireDate,
            long createdBy)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                throw new DomainException("شماره سریال الزامی است");

            return new InventoryItem
            {
                PartId = partId,
                SerialNumber = serialNumber.Trim().ToUpperInvariant(),
                StoreId = storeId,
                OwnerOrganizationId = ownerOrganizationId,
                ManufactureDate = manufactureDate,
                ExpireDate = expireDate,
                Quantity = 1,
                Status = InventoryStatus.InStock,
                CreatedBy = createdBy
            };
        }

        public static InventoryItem CreateBatch(
            long partId,
            string batchNumber,
            decimal quantity,
            long? storeId,
            long? ownerOrganizationId,
            DateTime? manufactureDate,
            DateTime? expireDate,
            long createdBy)
        {
            if (quantity <= 0)
                throw new DomainException("تعداد باید بزرگ‌تر از صفر باشد");

            return new InventoryItem
            {
                PartId = partId,
                BatchNumber = batchNumber?.Trim().ToUpperInvariant(),
                Quantity = quantity,
                StoreId = storeId,
                OwnerOrganizationId = ownerOrganizationId,
                ManufactureDate = manufactureDate,
                ExpireDate = expireDate,
                Status = InventoryStatus.InStock,
                CreatedBy = createdBy
            };
        }

        public void Allocate()
        {
            if (Status != InventoryStatus.InStock)
                throw new DomainException("فقط قطعات موجود در انبار قابل رزرو هستند");

            Status = InventoryStatus.Allocated;
        }

        public void Install(long aircraftId, decimal? flightHours, int? cycles)
        {
            if (Status != InventoryStatus.InStock && Status != InventoryStatus.Allocated)
                throw new DomainException("وضعیت قطعه برای نصب مناسب نیست");

            AircraftId = aircraftId;
            StoreId = null;
            Status = InventoryStatus.Installed;
            InstallDate = DateTime.UtcNow;
            FlightHoursAtInstall = flightHours;
            CyclesAtInstall = cycles;
        }

        public void ReturnToStock(decimal quantity, long? toStoreId = null)
        {
            if (quantity <= 0)
                throw new DomainException("مقدار برگشت باید بزرگ‌تر از صفر باشد.");

            var allowed =
                Status == InventoryStatus.Issued
                || Status == InventoryStatus.Installed
                || Status == InventoryStatus.OutForRepair
                || Status == InventoryStatus.Allocated;

            if (!allowed)
                throw new DomainException("وضعیت فعلی قابل برگشت به انبار نیست.");

            if (!string.IsNullOrWhiteSpace(SerialNumber))
            {
                Quantity = 1;
                Status = InventoryStatus.InStock;
                AircraftId = null;
                if (toStoreId.HasValue)
                    StoreId = toStoreId;
                // برگشت معمولاً دوباره ممکن است نیاز به Putaway داشته باشد — Application تصمیم می‌گیرد
                return;
            }

            Quantity = (Quantity ?? 0) + quantity;
            Status = InventoryStatus.InStock;
            if (toStoreId.HasValue)
                StoreId = toStoreId;
        }

        public void SendForRepair()
        {
            Status = InventoryStatus.OutForRepair;
        }

        public void Quarantine(string reason)
        {
            Status = InventoryStatus.Quarantined;
            Note = reason;
        }

        public void Scrap(string reason)
        {
            Status = InventoryStatus.Scrapped;
            Note = reason;
        }

        public bool CanProceedToPlacement()
        {
            return InspectionStatus == InspectionStatus.NotRequired
                || InspectionStatus == InspectionStatus.Approved
                || InspectionStatus == InspectionStatus.Overridden;
        }

        public void ApplyInspectionOutcome(InspectionStatus status)
        {
            InspectionStatus = status;
        }

        public void MarkNeedsPutaway(bool value) => NeedsPutaway = value;

        public void PutAway(long toZoneId, long? fromZoneId, long userId)
        {
            if (toZoneId <= 0)
                throw new DomainException("زون مقصد الزامی است.");

            if (Status != InventoryStatus.InStock && Status != InventoryStatus.Quarantined)
                throw new DomainException("فقط موجودی قابل چیدمان است.");

            ZoneId = toZoneId;
            CurrentZoneId = toZoneId;
            NeedsPutaway = false;
        }

        public void Issue(decimal quantity, IssuePurpose purpose = IssuePurpose.General)
        {
            if (quantity <= 0)
                throw new DomainException("مقدار خروج باید بزرگ‌تر از صفر باشد.");

            if (Status != InventoryStatus.InStock && Status != InventoryStatus.Allocated)
                throw new DomainException("وضعیت فعلی اجازه خروج نمی‌دهد.");

            if (!string.IsNullOrWhiteSpace(SerialNumber))
            {
                Quantity = 0;
                Status = MapIssueStatus(purpose);
                return;
            }

            var onHand = Quantity ?? 0;
            if (quantity > onHand)
                throw new DomainException($"موجودی کافی نیست. موجود: {onHand}");

            Quantity = onHand - quantity;
            if (Quantity <= 0)
            {
                Quantity = 0;
                Status = MapIssueStatus(purpose);
            }
            // اگر بخشی از Batch خارج شد و باقی ماند → Status همان InStock
        }

        private static InventoryStatus MapIssueStatus(IssuePurpose purpose) =>
            purpose switch
            {
                IssuePurpose.InstallOnAircraft => InventoryStatus.Installed,
                IssuePurpose.SendToShop => InventoryStatus.OutForRepair,
                IssuePurpose.WorkOrder => InventoryStatus.Allocated, // یا Issued
                _ => InventoryStatus.Issued
            };


        public void MarkInTransit(long? toStoreId = null)
        {
            if (Status != InventoryStatus.InStock && Status != InventoryStatus.Allocated)
                throw new DomainException("وضعیت برای انتقال مناسب نیست.");
            Status = InventoryStatus.InTransit;
        }

        public void ReceiveFromTransfer(long toStoreId, bool needsPutaway)
        {
            if (Status != InventoryStatus.InTransit)
                throw new DomainException("قلم در وضعیت InTransit نیست.");

            StoreId = toStoreId;
            Status = InventoryStatus.InStock;
            ZoneId = null;
            if (needsPutaway)
                MarkNeedsPutaway(true);
        }

        public void AdjustQuantity(decimal newQuantity)
        {
            if (newQuantity < 0)
                throw new DomainException("مقدار نمی‌تواند منفی باشد.");

            if (!string.IsNullOrWhiteSpace(SerialNumber))
            {
                // سریال: یا هست (1) یا نیست (0 / وضعیت)
                if (newQuantity > 1)
                    throw new DomainException("سریال حداکثر مقدار 1 دارد.");
                Quantity = newQuantity;
                if (newQuantity == 0)
                    Status = InventoryStatus.Unknown; // یا Scrapped طبق سیاست
                else
                    Status = InventoryStatus.InStock;
                return;
            }

            Quantity = newQuantity;
            if (Quantity <= 0)
            {
                Quantity = 0;
                Status = InventoryStatus.Unknown;
            }
            else if (Status != InventoryStatus.InStock)
                Status = InventoryStatus.InStock;
        }

        public void Scrap(decimal quantity)
        {
            if (Status == InventoryStatus.Scrapped)
                throw new DomainException("این قلم قبلاً اسقاط شده است.");

            if (quantity <= 0)
                throw new DomainException("مقدار اسقاط باید بزرگ‌تر از صفر باشد.");

            if (!string.IsNullOrWhiteSpace(SerialNumber))
            {
                Quantity = 0;
                Status = InventoryStatus.Scrapped;
                NeedsPutaway = false;
                ZoneId = null;
                return;
            }

            var onHand = Quantity ?? 0;
            if (quantity > onHand)
                throw new DomainException($"مقدار اسقاط از موجودی بیشتر است. موجود: {onHand}");

            Quantity = onHand - quantity;
            if (Quantity <= 0)
            {
                Quantity = 0;
                Status = InventoryStatus.Scrapped;
                NeedsPutaway = false;
                ZoneId = null;
            }
        }

        public void MoveToQuarantine()
        {
            if (Status == InventoryStatus.Scrapped)
                throw new DomainException("قلم اسقاط‌شده قابل قرنطینه نیست.");
            if (Status == InventoryStatus.Quarantined)
                throw new DomainException("قلم هم‌اکنون در قرنطینه است.");

            Status = InventoryStatus.Quarantined;
        }

        public void ReleaseFromQuarantine()
        {
            if (Status != InventoryStatus.Quarantined)
                throw new DomainException("قلم در وضعیت قرنطینه نیست.");

            Status = InventoryStatus.InStock;
        }

        public void Allocate(decimal quantity)
        {
            if (Status != InventoryStatus.InStock)
                throw new DomainException("فقط موجودی InStock قابل رزرو است.");

            if (NeedsPutaway)
                throw new DomainException("قلم منتظر Putaway است و قابل رزرو نیست.");

            if (quantity <= 0)
                throw new DomainException("مقدار رزرو باید بزرگ‌تر از صفر باشد.");

            if (!string.IsNullOrWhiteSpace(SerialNumber))
            {
                Status = InventoryStatus.Allocated;
                return;
            }

            var onHand = Quantity ?? 0;
            if (quantity > onHand)
                throw new Exception($"مقدار رزرو از موجودی بیشتر است. موجود: {onHand}");

            // برای Batch: کل قلم یا بخشی — در فاز ۱ کل قلم را Allocated می‌کنیم
            // اگر بخواهی رزرو جزئی بدون شکستن قلم، بعداً باید خط جدا/قلم جدا ساخته شود
            Status = InventoryStatus.Allocated;
        }

        public void ReleaseAllocation()
        {
            if (Status != InventoryStatus.Allocated)
                throw new Exception("قلم در وضعیت Allocated نیست.");

            Status = InventoryStatus.InStock;
        }

        public void SetAircraft(long? aircraftId)
        {
            AircraftId = aircraftId;
        }
    }
}
