using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.ReceiptAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.ReceiptAgg
{
    public class Receipt : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public ReceiptStatus Status { get; private set; }
        public string SupplierName { get; private set; }
        public string ReferenceDoc { get; private set; }
        public DateTime? ReceivedAt { get; private set; }
        public string Note { get; private set; }
        public long CreatedBy { get; private set; }
        public bool IsActive { get; private set; }

        private readonly List<ReceiptLine> _lines = new();
        public IReadOnlyList<ReceiptLine> Lines => _lines.AsReadOnly();

        protected Receipt() { }

        public static Receipt Create(
            string number,
            long organizationId,
            long storeId,
            string supplierName,
            string referenceDoc,
            string note,
            long createdBy)
        {
            if (organizationId <= 0)
                throw new InvalidOperationException("سازمان الزامی است.");
            if (storeId <= 0)
                throw new InvalidOperationException("انبار الزامی است.");

            if (string.IsNullOrWhiteSpace(number))
                number = $"RCV-{DateTime.UtcNow:yyyyMMddHHmmss}";

            return new Receipt
            {
                Number = number.Trim().ToUpperInvariant(),
                OrganizationId = organizationId,
                StoreId = storeId,
                Status = ReceiptStatus.Draft,
                SupplierName = string.IsNullOrWhiteSpace(supplierName) ? null : supplierName.Trim(),
                ReferenceDoc = string.IsNullOrWhiteSpace(referenceDoc) ? null : referenceDoc.Trim(),
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                CreatedBy = createdBy,
                IsActive = true
            };
        }

        public ReceiptLine AddLine(
            long partId,
            string partNumber,
            decimal qtyExpected,
            string unit,
            string serialNumber,
            string batchNumber,
            bool allowWhenCompleted = false)
        {
            EnsureCanAddLine(allowWhenCompleted);

            EnsureEditable();

            var lineNo = _lines.Count == 0 ? 1 : _lines.Max(x => x.LineNo) + 1;
            var line = ReceiptLine.Create(
                Id, lineNo, partId, partNumber, qtyExpected, unit, serialNumber, batchNumber);

            _lines.Add(line);
            return line;
        }

        public void StartInspection(long userId)
        {
            if (Status is not (ReceiptStatus.Draft or ReceiptStatus.InInspection))
                throw new InvalidOperationException("فقط پیش‌نویس یا در حال بازرسی قابل شروع است.");

            if (!_lines.Any())
                throw new InvalidOperationException("حداقل یک خط لازم است.");

            Status = ReceiptStatus.InInspection;
            ReceivedAt ??= DateTime.UtcNow;

            foreach (var line in _lines.Where(x => x.Status == ReceiptLineStatus.Pending))
                line.MarkInInspection();

            Touch(userId);
        }

        public void AcceptLine(
            long lineId,
            decimal qtyAccepted,
            long? zoneId,
            long? inventoryItemId,
            long userId,
            bool allowOverReceipt)
        {
            var line = GetLine(lineId);
            line.Accept(qtyAccepted, zoneId, inventoryItemId, allowOverReceipt);
            RecalculateStatus();
            Touch(userId);
        }

        public void RejectLine(long lineId, string reason, long userId)
        {
            var line = GetLine(lineId);
            line.Reject(reason);
            RecalculateStatus();
            Touch(userId);
        }

        public void Cancel(long userId, bool allowCancelCompleted)
        {
            if (Status == ReceiptStatus.Cancelled)
                return;

            if (Status == ReceiptStatus.Completed && !allowCancelCompleted)
                throw new DomainException("لغو سند تکمیل‌شده مجاز نیست.");

            Status = ReceiptStatus.Cancelled;
            IsActive = false;
            Touch(userId);
        }

        private void RecalculateStatus()
        {
            if (!_lines.Any())
            {
                Status = ReceiptStatus.Draft;
                return;
            }

            var terminal = new[]
            {
                ReceiptLineStatus.Accepted,
                ReceiptLineStatus.Rejected
            };

            if (_lines.All(x => terminal.Contains(x.Status)))
                Status = ReceiptStatus.Completed;
            else if (_lines.Any(x => x.Status == ReceiptLineStatus.Accepted))
                Status = ReceiptStatus.PartiallyCompleted;
            else
                Status = ReceiptStatus.InInspection;
            //var allRejected = _lines.All(x => x.Status == ReceiptLineStatus.Rejected);
            //var anyAccepted = _lines.Any(x => x.Status == ReceiptLineStatus.Accepted);

            //if (allRejected)
            //    Status = ReceiptStatus.Completed; // یا اگر enum داری: Rejected
            //else if (anyAccepted && _lines.All(IsTerminal))
            //    Status = ReceiptStatus.Completed;
            //else if (anyAccepted)
            //    Status = ReceiptStatus.PartiallyCompleted;
        }

        private ReceiptLine GetLine(long lineId)
        {
            var line = _lines.FirstOrDefault(x => x.Id == lineId);
            if (line == null)
                throw new InvalidOperationException("خط دریافت یافت نشد.");
            return line;
        }

        private void EnsureCanAddLine(bool allowWhenCompleted)
        {
            if (Status is ReceiptStatus.Draft or ReceiptStatus.InInspection)
                return;

            if (Status == ReceiptStatus.Completed && allowWhenCompleted)
                return;

            throw new DomainException("در این وضعیت امکان افزودن خط نیست.");
        }

        private void EnsureEditable()
        {
            if (Status is not (ReceiptStatus.Draft or ReceiptStatus.InInspection))
                throw new InvalidOperationException("در این وضعیت امکان افزودن خط نیست.");
        }

        public void ReopenForAdminEdit(long userId)
        {
            if (Status != ReceiptStatus.Completed)
                throw new DomainException("فقط سند تکمیل‌شده قابل بازگشایی است.");

            Status = ReceiptStatus.InInspection;
            Touch(userId);
        }

        private void Touch(long userId)
        {
            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = userId;
        }

        public void EditHeader(
            string number,
            long storeId,
            string supplierName,
            string referenceDoc,
            string note,
            bool allowWhenCompleted = false)
        {
            if (Status == ReceiptStatus.Cancelled)
                throw new InvalidOperationException("سند لغو شده قابل ویرایش نیست.");

            if (Status == ReceiptStatus.Completed && !allowWhenCompleted)
                throw new InvalidOperationException("سند تکمیل‌شده فقط توسط ادمین کل قابل ویرایش است.");

            if (storeId <= 0)
                throw new ArgumentException("انبار الزامی است.");

            if (!string.IsNullOrWhiteSpace(number))
                Number = number.Trim().ToUpperInvariant();

            StoreId = storeId;
            SupplierName = string.IsNullOrWhiteSpace(supplierName) ? string.Empty : supplierName.Trim();
            ReferenceDoc = string.IsNullOrWhiteSpace(referenceDoc) ? string.Empty : referenceDoc.Trim();
            Note = string.IsNullOrWhiteSpace(note) ? string.Empty : note.Trim();
        }

    }
}