using System;
using System.Collections.Generic;
using System.Linq;
using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.IssueRequest;
using PartManagement.Application.Contracts.Inventory.IssueRequest.Commands;
using PartManagement.Application.Contracts.Inventory.IssueRequest.DTOs;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;

namespace PartManagement.Application.Inventory
{
    public class IssueRequestApplication : IIssueRequestApplication
    {
        private readonly IIssueRequestRepository _repository;
        private readonly IAuthHelper _authHelper;
        private readonly IDocumentNumberGenerator _numberGenerator;

        public IssueRequestApplication(
            IIssueRequestRepository repository,
            IAuthHelper authHelper,
            IDocumentNumberGenerator numberGenerator)
        {
            _repository = repository;
            _authHelper = authHelper;
            _numberGenerator = numberGenerator;
        }

        public OperationResult Create(CreateIssueRequestCommand command)
        {
            var result = new OperationResult();
            if (command.Lines == null || !command.Lines.Any())
                return result.Failed("حداقل یک خط لازم است.");

            try
            {
                var orgId = _authHelper.CurrentAccountOrganizationId() ?? 0;
                var number = _numberGenerator.Next("IR", orgId);
                var userId = _authHelper.CurrentAccountId();

                var request = IssueRequest.Create(
                    number, orgId, command.StoreId, userId,
                    command.WorkOrderId, command.AircraftId, command.Note);

                foreach (var line in command.Lines)
                {
                    request.AddLine(IssueRequestLine.Create(
                        line.PartId, line.QuantityRequested, line.Note));
                }

                _repository.Create(request);
                _repository.SaveChanges();
                return result.Succeeded("درخواست خروج ثبت شد. " + number);
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Submit(long id)
        {
            var result = new OperationResult();
            var request = _repository.GetWithLines(id);
            if (request == null)
                return result.Failed("درخواست یافت نشد.");

            try
            {
                request.Submit();
                _repository.SaveChanges();
                return result.Succeeded("درخواست ارسال شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Approve(ApproveIssueRequestCommand command)
        {
            var result = new OperationResult();
            var request = _repository.GetWithLines(command.IssueRequestId);
            if (request == null)
                return result.Failed("درخواست یافت نشد.");

            try
            {
                foreach (var lineInput in command.Lines ?? new List<IssueRequestApproveLineInput>())
                {
                    var line = request.Lines.FirstOrDefault(x => x.Id == lineInput.LineId);
                    if (line != null)
                        line.Approve(lineInput.QuantityApproved);
                }

                request.Approve(_authHelper.CurrentAccountId());
                _repository.SaveChanges();
                return result.Succeeded("درخواست تأیید شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Reject(RejectIssueRequestCommand command)
        {
            var result = new OperationResult();
            var request = _repository.GetWithLines(command.IssueRequestId);
            if (request == null)
                return result.Failed("درخواست یافت نشد.");

            try
            {
                request.Reject(_authHelper.CurrentAccountId());
                _repository.SaveChanges();
                return result.Succeeded("درخواست رد شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(long id)
        {
            var result = new OperationResult();
            var request = _repository.Get(id);
            if (request == null)
                return result.Failed("درخواست یافت نشد.");

            try
            {
                request.Cancel();
                _repository.SaveChanges();
                return result.Succeeded("درخواست لغو شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public IssueRequestDto GetDetails(long id)
        {
            return Map(_repository.GetWithLines(id));
        }

        public List<IssueRequestDto> Search(long? storeId, IssueRequestStatus? status)
        {
            long? orgId = _authHelper.CurrentAccountIsAdmin()
                ? null
                : _authHelper.CurrentAccountOrganizationId();

            var list = _repository.Search(storeId, status, orgId) ?? new List<IssueRequest>();
            return list.Select(x => Map(x, false)).ToList();
        }

        private static IssueRequestDto Map(IssueRequest entity, bool includeLines = true)
        {
            if (entity == null)
                return null;

            return new IssueRequestDto
            {
                Id = entity.Id,
                Number = entity.Number,
                StoreId = entity.StoreId,
                WorkOrderId = entity.WorkOrderId,
                AircraftId = entity.AircraftId,
                Status = entity.Status,
                Note = entity.Note ?? string.Empty,
                ApprovedAt = entity.ApprovedAt,
                Lines = includeLines
                    ? entity.Lines.Select(l => new IssueRequestLineDto
                    {
                        Id = l.Id,
                        PartId = l.PartId,
                        QuantityRequested = l.QuantityRequested,
                        QuantityApproved = l.QuantityApproved,
                        Note = l.Note ?? string.Empty
                    }).ToList()
                    : new List<IssueRequestLineDto>()
            };
        }
    }
}