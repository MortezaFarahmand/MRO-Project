using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.ReceiptAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.ReceiptAgg
{
    public class ReceiptLine : EntityBase
    {
        public long ReceiptId { get; private set; }
        public long PartId { get; private set; }
        public string PartNumber { get; private set; }
        public decimal QtyExpected { get; private set; }
        public decimal QtyAccepted { get; private set; }
        public string Unit { get; private set; }
        public string SerialNumber { get; private set; }
        public string BatchNumber { get; private set; }
        public ReceiptLineStatus Status { get; private set; }
        public long? TargetZoneId { get; private set; }
        public long? InventoryItemId { get; private set; }
        public string RejectReason { get; private set; }
        public int LineNo { get; private set; }

        protected ReceiptLine() { }

        internal static ReceiptLine Create(
            long receiptId,
            int lineNo,
            long partId,
            string partNumber,
            decimal qtyExpected,
            string unit,
            string serialNumber,
            string batchNumber)
        {
            if (partId <= 0)
                throw new InvalidOperationException("پارت الزامی است.");
            if (qtyExpected <= 0)
                throw new InvalidOperationException("مقدار باید بزرگ‌تر از صفر باشد.");

            return new ReceiptLine
            {
                ReceiptId = receiptId,
                LineNo = lineNo,
                PartId = partId,
                PartNumber = partNumber?.Trim().ToUpperInvariant(),
                QtyExpected = qtyExpected,
                QtyAccepted = 0,
                Unit = string.IsNullOrWhiteSpace(unit) ? null : unit.Trim(),
                SerialNumber = string.IsNullOrWhiteSpace(serialNumber)
                    ? null
                    : serialNumber.Trim().ToUpperInvariant(),
                BatchNumber = string.IsNullOrWhiteSpace(batchNumber)
                    ? null
                    : batchNumber.Trim().ToUpperInvariant(),
                Status = ReceiptLineStatus.Pending
            };
        }

        internal void MarkInInspection()
        {
            if (Status == ReceiptLineStatus.Pending)
                Status = ReceiptLineStatus.InInspection;
        }

        internal void Accept(
            decimal qtyAccepted,
            long? zoneId,
            long? inventoryItemId,
            bool allowOverReceipt)
        {
            if (Status is ReceiptLineStatus.Accepted or ReceiptLineStatus.Rejected)
                throw new DomainException("این خط قبلاً بسته شده است.");

            if (qtyAccepted <= 0)
                throw new DomainException("مقدار پذیرش نامعتبر است.");

            if (qtyAccepted > QtyExpected && !allowOverReceipt)
                throw new DomainException(
                    "پذیرش بیش از مقدار مورد انتظار فقط توسط ادمین مجاز است.");

            QtyAccepted = qtyAccepted;
            TargetZoneId = zoneId;
            InventoryItemId = inventoryItemId;
            Status = ReceiptLineStatus.Accepted;
            RejectReason = null;
        }

        internal void Reject(string reason)
        {
            if (Status == ReceiptLineStatus.Accepted)
                throw new InvalidOperationException("خط پذیرفته‌شده قابل رد نیست.");

            Status = ReceiptLineStatus.Rejected;
            QtyAccepted = 0;
            RejectReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        }

        internal void MoveToQuarantine(long? zoneId)
        {
            Status = ReceiptLineStatus.Quarantine;
            TargetZoneId = zoneId;
        }
    }
}