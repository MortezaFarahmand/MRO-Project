using System;
using System.Collections.Generic;
using System.Linq;
using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.IssueRequestAgg
{
    public class IssueRequest : EntityBase
    {
        public string Number { get; private set; }
        public long OrganizationId { get; private set; }
        public long StoreId { get; private set; }
        public long? RequestedBy { get; private set; }
        public long? WorkOrderId { get; private set; }
        public long? AircraftId { get; private set; }
        public IssueRequestStatus Status { get; private set; }
        public string? Note { get; private set; }
        public long? ApprovedBy { get; private set; }
        public DateTime? ApprovedAt { get; private set; }

        private readonly List<IssueRequestLine> _lines = new();
        public IReadOnlyList<IssueRequestLine> Lines => _lines;

        protected IssueRequest() { }

        public static IssueRequest Create(
            string number,
            long organizationId,
            long storeId,
            long requestedBy,
            long? workOrderId,
            long? aircraftId,
            string? note)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new DomainException("شماره درخواست الزامی است.");
            if (storeId <= 0)
                throw new DomainException("انبار الزامی است.");

            return new IssueRequest
            {
                Number = number,
                OrganizationId = organizationId,
                StoreId = storeId,
                RequestedBy = requestedBy,
                WorkOrderId = workOrderId,
                AircraftId = aircraftId,
                Status = IssueRequestStatus.Draft,
                Note = note ?? string.Empty,
                CreationDate = DateTime.UtcNow
            };
        }

        public void AddLine(IssueRequestLine line)
        {
            if (Status != IssueRequestStatus.Draft)
                throw new DomainException("فقط پیش‌نویس قابل افزودن خط است.");
            _lines.Add(line);
        }

        public void Submit()
        {
            if (Status != IssueRequestStatus.Draft)
                throw new DomainException("فقط پیش‌نویس قابل ارسال است.");
            if (!_lines.Any())
                throw new DomainException("حداقل یک خط لازم است.");

            Status = IssueRequestStatus.Submitted;
        }

        public void Approve(long userId)
        {
            if (Status != IssueRequestStatus.Submitted)
                throw new DomainException("فقط درخواست ارسال‌شده قابل تأیید است.");

            Status = IssueRequestStatus.Approved;
            ApprovedBy = userId;
            ApprovedAt = DateTime.UtcNow;
        }

        public void Reject(long userId)
        {
            if (Status != IssueRequestStatus.Submitted)
                throw new DomainException("فقط درخواست ارسال‌شده قابل رد است.");

            Status = IssueRequestStatus.Rejected;
            ApprovedBy = userId;
            ApprovedAt = DateTime.UtcNow;
        }

        public void MarkIssued()
        {
            if (Status != IssueRequestStatus.Approved)
                throw new DomainException("فقط درخواست تأییدشده قابل صدور است.");

            Status = IssueRequestStatus.Issued;
        }

        public void Cancel()
        {
            if (Status == IssueRequestStatus.Issued || Status == IssueRequestStatus.Rejected)
                throw new DomainException("این وضعیت قابل لغو نیست.");

            Status = IssueRequestStatus.Cancelled;
        }
    }
}