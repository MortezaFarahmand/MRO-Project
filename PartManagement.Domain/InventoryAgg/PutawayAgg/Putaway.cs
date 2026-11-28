using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.PutawayAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.PutawayAgg
{
    public class Putaway : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public PutawayStatus Status { get; private set; }
        public long? ReceiptId { get; private set; }          // اختیاری — منشأ Receiving
        public string SourceType { get; private set; }         // Receipt | RepairReturn | AircraftReturn | Manual | ...
        public long? SourceDocumentId { get; private set; }
        public long CreatedBy { get; private set; }
        public long? ConfirmedBy { get; private set; }
        public DateTime? ConfirmedAt { get; private set; }
        public string Note { get; private set; }

        private readonly List<PutawayLine> _lines = new();
        public IReadOnlyList<PutawayLine> Lines => _lines.AsReadOnly();

        protected Putaway() { }

        public static Putaway Create(
            string number,
            long organizationId,
            long storeId,
            long userId,
            string sourceType,
            long? sourceDocumentId,
            long? receiptId,
            string note)
        {
            return new Putaway
            {
                Number = string.IsNullOrWhiteSpace(number)
                    ? $"PA-{DateTime.UtcNow:yyyyMMddHHmmss}"
                    : number.Trim().ToUpperInvariant(),
                OrganizationId = organizationId,
                StoreId = storeId,
                Status = PutawayStatus.Draft,
                SourceType = sourceType ?? "Manual",
                SourceDocumentId = sourceDocumentId,
                ReceiptId = receiptId,
                CreatedBy = userId,
                Note = note ?? string.Empty
            };
        }

        public void AddLine(PutawayLine line)
        {
            if (Status != PutawayStatus.Draft)
                throw new InvalidOperationException("فقط پیش‌نویس قابل افزودن خط است.");
            _lines.Add(line);
        }

        public void Confirm(long userId)
        {
            if (Status != PutawayStatus.Draft)
                throw new InvalidOperationException("این سند قابل تأیید نیست.");
            if (!_lines.Any())
                throw new InvalidOperationException("حداقل یک خط لازم است.");

            Status = PutawayStatus.Confirmed;
            ConfirmedBy = userId;
            ConfirmedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId)
        {
            if (Status == PutawayStatus.Confirmed)
                throw new InvalidOperationException("سند تأییدشده قابل لغو نیست.");
            Status = PutawayStatus.Cancelled;
        }

        public void RemoveLine(long lineId)
        {
            if (Status != PutawayStatus.Draft)
                throw new InvalidOperationException("فقط پیش‌نویس.");
            var line = _lines.FirstOrDefault(x => x.Id == lineId)
                ?? throw new InvalidOperationException("خط یافت نشد.");
            _lines.Remove(line);
        }
    }
}
