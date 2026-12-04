using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.TransferAgg
{
    public class StockTransfer : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long FromStoreId { get; private set; }
        public long ToStoreId { get; private set; }
        public StockTransferStatus Status { get; private set; }
        public string Note { get; private set; }
        public long? ShippedBy { get; private set; }
        public DateTime? ShippedAt { get; private set; }
        public long? ReceivedBy { get; private set; }
        public DateTime? ReceivedAt { get; private set; }

        private readonly List<StockTransferLine> _lines = new();
        public IReadOnlyList<StockTransferLine> Lines => _lines;

        protected StockTransfer() { }

        public static StockTransfer Create(
            string number, long organizationId,
            long fromStoreId, long toStoreId, long userId, string note)
        {
            if (fromStoreId == toStoreId)
                throw new DomainException("انبار مبدأ و مقصد یکی است.");

            return new StockTransfer
            {
                Number = number,
                OrganizationId = organizationId,
                FromStoreId = fromStoreId,
                ToStoreId = toStoreId,
                Status = StockTransferStatus.Draft,
                Note = note ?? string.Empty
                // CreatedBy / CreationDate طبق EntityBase
            };
        }

        public void AddLine(StockTransferLine line)
        {
            if (Status != StockTransferStatus.Draft)
                throw new DomainException("فقط پیش‌نویس قابل افزودن خط است.");
            _lines.Add(line);
        }

        public void Ship(long userId)
        {
            if (Status != StockTransferStatus.Draft)
                throw new DomainException("فقط پیش‌نویس قابل ارسال است.");
            if (!_lines.Any())
                throw new DomainException("حداقل یک خط لازم است.");

            Status = StockTransferStatus.InTransit;
            ShippedBy = userId;
            ShippedAt = DateTime.UtcNow;
        }

        public void Receive(long userId)
        {
            if (Status != StockTransferStatus.InTransit)
                throw new DomainException("فقط محموله در راه قابل دریافت است.");

            Status = StockTransferStatus.Received;
            ReceivedBy = userId;
            ReceivedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId)
        {
            if (Status == StockTransferStatus.Received)
                throw new DomainException("سند دریافت‌شده قابل لغو نیست.");

            Status = StockTransferStatus.Cancelled;
        }
    }
}