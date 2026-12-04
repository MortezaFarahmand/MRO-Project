using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.IssueRequestAgg
{
    public class IssueRequestLine : EntityBase
    {
        public long IssueRequestId { get; private set; }
        public long PartId { get; private set; }
        public decimal QuantityRequested { get; private set; }
        public decimal? QuantityApproved { get; private set; }
        public string? Note { get; private set; }

        protected IssueRequestLine() { }

        public static IssueRequestLine Create(long partId, decimal quantityRequested, string? note)
        {
            if (partId <= 0)
                throw new DomainException("قطعه الزامی است.");
            if (quantityRequested <= 0)
                throw new DomainException("مقدار درخواستی باید بزرگ‌تر از صفر باشد.");

            return new IssueRequestLine
            {
                PartId = partId,
                QuantityRequested = quantityRequested,
                Note = note ?? string.Empty
            };
        }

        public void Approve(decimal quantityApproved)
        {
            if (quantityApproved < 0)
                throw new DomainException("مقدار تأییدشده نمی‌تواند منفی باشد.");
            if (quantityApproved > QuantityRequested)
                throw new DomainException("مقدار تأییدشده نمی‌تواند از درخواست بیشتر باشد.");

            QuantityApproved = quantityApproved;
        }
    }
}