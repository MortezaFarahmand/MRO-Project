using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.AdjustmentAgg
{
    public class StockAdjustment : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public StockAdjustmentStatus Status { get; private set; }
        public StockAdjustmentReason Reason { get; private set; }
        public string Note { get; private set; }
        public long? ConfirmedBy { get; private set; }
        public DateTime? ConfirmedAt { get; private set; }

        private readonly List<StockAdjustmentLine> _lines = new();
        public IReadOnlyList<StockAdjustmentLine> Lines => _lines;

        protected StockAdjustment() { }

        public static StockAdjustment Create(
            string number, long organizationId, long storeId,
            StockAdjustmentReason reason, string note)
        {
            return new StockAdjustment
            {
                Number = number,
                OrganizationId = organizationId,
                StoreId = storeId,
                Status = StockAdjustmentStatus.Draft,
                Reason = reason,
                Note = note ?? string.Empty
            };
        }

        public void AddLine(StockAdjustmentLine line)
        {
            if (Status != StockAdjustmentStatus.Draft)
                throw new Exception("فقط پیش‌نویس.");
            if (line.QuantityDelta == 0)
                throw new Exception("تغییر مقدار صفر است.");
            _lines.Add(line);
        }

        public void Confirm(long userId)
        {
            if (Status != StockAdjustmentStatus.Draft)
                throw new Exception("فقط پیش‌نویس قابل تأیید است.");
            if (_lines.Count == 0)
                throw new Exception("حداقل یک خط لازم است.");
            Status = StockAdjustmentStatus.Confirmed;
            ConfirmedBy = userId;
            ConfirmedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId)
        {
            if (Status == StockAdjustmentStatus.Confirmed)
                throw new Exception("تأییدشده قابل لغو نیست.");
            Status = StockAdjustmentStatus.Cancelled;
        }
    }
}