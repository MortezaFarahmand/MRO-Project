using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.StockCountAgg
{
    public class StockCount : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public StockCountStatus Status { get; private set; }
        public string Note { get; private set; }
        public long? PostedBy { get; private set; }
        public DateTime? PostedAt { get; private set; }
        public long? AdjustmentId { get; private set; }
        public int CurrentStage { get; private set; }
        public int MaxStages { get; private set; }
        public bool HasOverride { get; private set; }
        public long? OverrideBy { get; private set; }
        public string? OverrideNote { get; private set; }

        private readonly List<StockCountLine> _lines = new();
        public IReadOnlyList<StockCountLine> Lines => _lines;

        protected StockCount() { }

        public static StockCount Create(string number, long organizationId, long storeId, string note, int maxStages = 1)
        {
            //if (organizationId <= 0)
            //    throw new DomainException("سازمان الزامی است.");
            if (storeId <= 0)
                throw new DomainException("انبار الزامی است.");

            var stages = maxStages < 1 ? 1 : (maxStages > 3 ? 3 : maxStages);

            return new StockCount
            {
                Number = number,
                OrganizationId = organizationId,
                StoreId = storeId,
                Status = StockCountStatus.Draft,
                Note = note ?? string.Empty,
                MaxStages = stages,
                CurrentStage = 1,
                CreationDate = DateTime.UtcNow
            };
        }

        public void AddLine(StockCountLine line)
        {
            if (Status != StockCountStatus.Draft)
                throw new DomainException("فقط پیش‌نویس شمارش قابل تغییر است.");
            _lines.Add(line);
        }

        public void SetCountedForStage(long lineId, decimal quantity, int stage)
        {
            if (Status != StockCountStatus.Draft)
                throw new DomainException("فقط پیش‌نویس شمارش قابل تغییر است.");
            if (stage != CurrentStage)
                throw new DomainException("مرحله شمارش با مرحله فعلی سند مطابقت ندارد.");

            var line = _lines.FirstOrDefault(x => x.Id == lineId);
            if (line == null)
                throw new DomainException("ردیف شمارش یافت نشد.");

            line.SetCountedForStage(quantity, stage);
        }

        public void AdvanceStage()
        {
            if (Status != StockCountStatus.Draft)
                throw new DomainException("فقط پیش‌نویس قابل تغییر مرحله است.");
            if (CurrentStage >= MaxStages)
                throw new DomainException("مرحله بعدی وجود ندارد.");

            CurrentStage++;
        }

        public void Confirm(long userId, long? adjustmentId)
        {
            if (Status != StockCountStatus.Draft)
                throw new DomainException("فقط پیش‌نویس قابل تأیید است.");
            if (!_lines.Any(x => x.FinalCounted.HasValue))
                throw new DomainException("حداقل یک مقدار شمارش لازم است.");

            Status = StockCountStatus.Confirmed;
            PostedBy = userId;
            PostedAt = DateTime.UtcNow;
            AdjustmentId = adjustmentId;
        }

        public void Cancel()
        {
            if (Status == StockCountStatus.Confirmed)
                throw new DomainException("شمارش تأییدشده قابل لغو نیست.");
            Status = StockCountStatus.Cancelled;
        }

        public void SetOverride(long userId, string note)
        {
            HasOverride = true;
            OverrideBy = userId;
            OverrideNote = note ?? string.Empty;
        }
    }
}