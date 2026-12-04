using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.AllocationAgg
{
    public class StockAllocation : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public long? WorkOrderId { get; private set; }
        public long? AircraftId { get; private set; }
        public StockAllocationStatus Status { get; private set; }
        public string? Note { get; private set; }
        public long? ConfirmedBy { get; private set; }
        public DateTime? ConfirmedAt { get; private set; }
        public long? ReleasedBy { get; private set; }
        public DateTime? ReleasedAt { get; private set; }

        private readonly List<StockAllocationLine> _lines = new List<StockAllocationLine>();
        public IReadOnlyCollection<StockAllocationLine> Lines => _lines.AsReadOnly();

        protected StockAllocation()
        {
        }

        public static StockAllocation Create(
            string number,
            long organizationId,
            long storeId,
            long? workOrderId,
            long? aircraftId,
            string note)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new Exception("شماره سند رزرو الزامی است.");
            if (storeId <= 0)
                throw new Exception("انبار الزامی است.");

            return new StockAllocation
            {
                Number = number,
                OrganizationId = organizationId,
                StoreId = storeId,
                WorkOrderId = workOrderId,
                AircraftId = aircraftId,
                Status = StockAllocationStatus.Draft,
                Note = note ?? string.Empty
            };
        }

        public void AddLine(StockAllocationLine line)
        {
            if (Status != StockAllocationStatus.Draft)
                throw new Exception("فقط پیش‌نویس قابل افزودن خط است.");
            if (line == null)
                throw new Exception("خط رزرو نامعتبر است.");

            _lines.Add(line);
        }

        public void Confirm(long userId)
        {
            if (Status != StockAllocationStatus.Draft)
                throw new Exception("فقط پیش‌نویس قابل تأیید است.");
            if (_lines.Count == 0)
                throw new Exception("حداقل یک خط رزرو لازم است.");

            Status = StockAllocationStatus.Active;
            ConfirmedBy = userId;
            ConfirmedAt = DateTime.UtcNow;
        }

        public void Release(long userId)
        {
            if (Status != StockAllocationStatus.Active)
                throw new Exception("فقط رزرو فعال قابل آزادسازی است.");

            Status = StockAllocationStatus.Released;
            ReleasedBy = userId;
            ReleasedAt = DateTime.UtcNow;
        }

        public void MarkConsumed(long userId)
        {
            if (Status != StockAllocationStatus.Active)
                throw new Exception("فقط رزرو فعال قابل مصرف است.");

            Status = StockAllocationStatus.Consumed;
            ReleasedBy = userId;
            ReleasedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId)
        {
            if (Status == StockAllocationStatus.Consumed)
                throw new Exception("رزرو مصرف‌شده قابل لغو نیست.");
            if (Status == StockAllocationStatus.Released)
                throw new Exception("رزرو آزادشده قابل لغو نیست.");

            Status = StockAllocationStatus.Cancelled;
        }
    }
}