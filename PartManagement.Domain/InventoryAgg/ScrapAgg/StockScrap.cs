using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.ScrapAgg
{
    public class StockScrap : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public StockScrapStatus Status { get; private set; }
        public StockScrapReason Reason { get; private set; }
        public string? Note { get; private set; }
        public long? ConfirmedBy { get; private set; }
        public DateTime? ConfirmedAt { get; private set; }

        private readonly List<StockScrapLine> _lines = new List<StockScrapLine>();
        public IReadOnlyList<StockScrapLine> Lines => _lines.AsReadOnly();

        protected StockScrap()
        {
        }

        public static StockScrap Create(
            string number,
            long organizationId,
            long storeId,
            StockScrapReason reason,
            string note)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new Exception("شماره سند اسقاط الزامی است.");
            if (storeId <= 0)
                throw new Exception("انبار الزامی است.");

            return new StockScrap
            {
                Number = number,
                OrganizationId = organizationId,
                StoreId = storeId,
                Status = StockScrapStatus.Draft,
                Reason = reason,
                Note = note ?? string.Empty
            };
        }

        public void AddLine(StockScrapLine line)
        {
            if (Status != StockScrapStatus.Draft)
                throw new Exception("فقط سند پیش‌نویس قابل افزودن خط است.");
            if (line == null)
                throw new Exception("خط اسقاط نامعتبر است.");

            _lines.Add(line);
        }

        public void Confirm(long userId)
        {
            if (Status != StockScrapStatus.Draft)
                throw new Exception("فقط سند پیش‌نویس قابل تأیید است.");
            if (_lines.Count == 0)
                throw new Exception("حداقل یک خط اسقاط لازم است.");

            Status = StockScrapStatus.Confirmed;
            ConfirmedBy = userId;
            ConfirmedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId)
        {
            if (Status == StockScrapStatus.Confirmed)
                throw new Exception("سند تأییدشده قابل لغو نیست.");

            Status = StockScrapStatus.Cancelled;
        }
    }
}