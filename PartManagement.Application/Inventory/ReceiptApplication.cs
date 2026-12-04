using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Receipt;
using PartManagement.Application.Contracts.Inventory.Receipt.Commands;
using PartManagement.Application.Contracts.Inventory.Receipt.DTOs;
using PartManagement.Application.Contracts.Inventory.Receipt.Queries;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;
using PartManagement.Domain.InventoryAgg.ReceiptAgg.Enum;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg.Enum;
using PartManagement.Domain.Stock.StoreAgg;
using System.Collections.Generic;
using System.Linq;

namespace PartManagement.Application.Inventory
{
    public class ReceiptApplication : IReceiptApplication
    {
        private readonly IReceiptRepository _receiptRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IReceivingInspectionItemRepository _checklistRepository;
        private readonly IReceivingInspectionResultRepository _inspectionResultRepository;
        private readonly IReceivingInspectionApplication _receivingInspectionApplication;
        private readonly IAuthHelper _authHelper;
        private readonly IStoreApplication _storeApplication;

        public ReceiptApplication(
            IReceiptRepository receiptRepository,
            IStoreRepository storeRepository,
            IReceivingInspectionItemRepository checklistRepository,
            IReceivingInspectionResultRepository inspectionResultRepository,
            IReceivingInspectionApplication receivingInspectionApplication,
            IStoreApplication storeApplication, IAuthHelper authHelper)
        {
            _receiptRepository = receiptRepository;
            _storeRepository = storeRepository;
            _checklistRepository = checklistRepository;
            _inspectionResultRepository = inspectionResultRepository;
            _receivingInspectionApplication = receivingInspectionApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        private bool IsSystemAdmin() => _authHelper.CurrentAccountIsAdmin();
        private bool IsOrgAdmin() => _authHelper.CurrentAccountIsOrganizationAdmin();
        private bool IsSystemOrOrgAdmin() => IsSystemAdmin() || IsOrgAdmin();

        public OperationResult Create(CreateReceiptCommand command)
        {
            var result = new OperationResult();
            var userId = _authHelper.CurrentAccountId();
            var orgId = command.OrganizationId ?? _authHelper.CurrentAccountOrganizationId();

            if (!orgId.HasValue || orgId <= 0)
                return result.Failed("سازمان الزامی است.");

            if (!IsSystemAdmin())
                orgId = _authHelper.CurrentAccountOrganizationId();

            if (command.StoreId <= 0)
                return result.Failed("انبار الزامی است.");

            if (!string.IsNullOrWhiteSpace(command.Number) &&
                _receiptRepository.ExistsNumber(command.Number, orgId.Value))
                return result.Failed("شماره سند تکراری است.");

            var receipt = Receipt.Create(
                command.Number,
                orgId.Value,
                command.StoreId,
                command.SupplierName,
                command.ReferenceDoc,
                command.Note,
                userId);

            _receiptRepository.Create(receipt);
            _receiptRepository.SaveChanges(); // Id برای خطوط

            if (command.Lines != null)
            {
                foreach (var line in command.Lines.Where(x => x.PartId > 0 && x.QtyExpected > 0))
                {
                    receipt.AddLine(
                        line.PartId,
                        line.PartNumber,
                        line.QtyExpected,
                        line.Unit,
                        line.SerialNumber,
                        line.BatchNumber,
                        allowWhenCompleted: false);
                }
                _receiptRepository.SaveChanges();
            }

            return result.Succeeded("سند ورود ثبت شد.");
        }

        public OperationResult AddLine(AddReceiptLineCommand command)
        {
            var result = new OperationResult();
            var receipt = _receiptRepository.GetWithLines(command.ReceiptId);
            if (receipt == null)
                return result.Failed("سند یافت نشد.");

            if (receipt.Status is ReceiptStatus.Draft or ReceiptStatus.InInspection)
            {
                if (!IsSystemOrOrgAdmin())
                    return result.Failed("افزودن خط فقط برای ادمین مجاز است.");
            }
            else if (receipt.Status == ReceiptStatus.Completed)
            {
                if (!IsSystemAdmin())
                    return result.Failed("ویرایش سند تکمیل‌شده فقط برای ادمین کل مجاز است.");
            }
            else
                return result.Failed("در این وضعیت امکان افزودن خط نیست.");

            if (!IsSystemAdmin() &&
                receipt.OrganizationId != _authHelper.CurrentAccountOrganizationId())
                return result.Failed("دسترسی به این سند مجاز نیست.");

            try
            {
                receipt.AddLine(
                    command.PartId,
                    command.PartNumber,
                    command.QtyExpected,
                    command.Unit,
                    command.SerialNumber,
                    command.BatchNumber,
                    allowWhenCompleted: IsSystemAdmin());

                _receiptRepository.SaveChanges();
                return result.Succeeded("خط اضافه شد.");
            }
            catch (System.Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult StartInspection(StartReceiptInspectionCommand command)
        {
            var result = new OperationResult();
            var receipt = _receiptRepository.GetWithLines(command.ReceiptId);
            if (receipt == null)
                return result.Failed("سند یافت نشد.");

            if (receipt.Lines == null || !receipt.Lines.Any())
                return result.Failed("سند فاقد خط است.");

            try
            {
                receipt.StartInspection(_authHelper.CurrentAccountId());
                _receiptRepository.SaveChanges();

                var created = 0;
                var skipped = 0;
                string lastMsg = null;

                foreach (var line in receipt.Lines)
                {
                    var r = _receivingInspectionApplication.CreateResultForReceipt(
                        receipt.Id,
                        line.Id,
                        null,
                        receipt.StoreId,
                        stockTypeId: null,
                        partKeyword: null);

                    lastMsg = r.Message;
                    if (r.IsSucceeded)
                    {
                        if (r.Message != null &&
                            (r.Message.Contains("لازم نیست") || r.Message.Contains("از قبل")))
                            skipped++;
                        else
                            created++;
                    }
                    else
                        return result.Failed(r.Message);
                }

                if (created == 0 && skipped > 0)
                    return result.Succeeded(lastMsg ?? "بازرسی ایجاد نشد (policy یا تکراری).");

                return result.Succeeded(
                    created > 0
                        ? $"بازرسی شروع شد. تعداد Result جدید: {created}"
                        : "وضعیت سند به‌روز شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }
        //public OperationResult StartInspection(StartReceiptInspectionCommand command)
        //{
        //    var result = new OperationResult();
        //    var receipt = _receiptRepository.GetWithLines(command.ReceiptId);
        //    if (receipt == null)
        //        return result.Failed("سند یافت نشد.");

        //    try
        //    {
        //        receipt.StartInspection(_authHelper.CurrentAccountId());
        //        _receiptRepository.SaveChanges();

        //        var store = _storeRepository.GetWithDetails(receipt.StoreId);
        //        // Include ReceivingPolicy در Get اگر owned/separate است
        //        int? deadlineHours = store?.ReceivingPolicy?.InspectionDeadlineHours;

        //        // چک‌لیست فعال (بدون فیلتر stockType در فاز ۱)
        //        var checklist = _checklistRepository.GetActiveOrdered();

        //        foreach (var line in receipt.Lines.Where(x =>
        //             x.Status == ReceiptLineStatus.Pending ||
        //             x.Status == ReceiptLineStatus.InInspection))
        //        {
        //            var createResult = _receivingInspectionApplication.CreateResultForReceipt(
        //                receipt.Id,
        //                line.Id,
        //                inventoryItemId: null,
        //                receipt.StoreId,
        //                stockTypeId: null,
        //                partKeyword: line.PartNumber);

        //            // اگر چک‌لیست خالی بود، کل Start را fail کن
        //            if (!createResult.IsSucceeded &&
        //                createResult.Message != null &&
        //                createResult.Message.Contains("چک‌لیست"))
        //            {
        //                return result.Failed(createResult.Message);
        //            }
        //            // «بازرسی لازم نیست» یا «از قبل وجود دارد» → ادامه
        //        }

        //        _receiptRepository.SaveChanges();
        //        // اگر Result روی Context جدا Save می‌خواهد و همان UnitOfWork نیست:
        //        // _inspectionResultRepository.SaveChanges();

        //        return result.Succeeded("بازرسی شروع شد.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return result.Failed(ex.Message);
        //    }
        //}

        public OperationResult AcceptLine(AcceptReceiptLineCommand command)
        {
            var result = new OperationResult();
            var receipt = _receiptRepository.GetWithLines(command.ReceiptId);
            if (receipt == null)
                return result.Failed("سند یافت نشد.");

            var allowOver = IsSystemOrOrgAdmin();

            try
            {
                // موجودی و حرکت انبار در مسیر تأیید بازرسی ساخته می‌شود (فاز ۱).
                // این متد فقط وضعیت خط را می‌پذیرد و موجودی جدا نمی‌سازد.
                receipt.AcceptLine(
                    command.LineId,
                    command.QtyAccepted,
                    command.ZoneId,
                    command.InventoryItemId,
                    _authHelper.CurrentAccountId(),
                    allowOver);

                _receiptRepository.SaveChanges();
                return result.Succeeded("خط پذیرش شد.");
            }
            catch (System.Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult RejectLine(RejectReceiptLineCommand command)
        {
            var result = new OperationResult();
            var receipt = _receiptRepository.GetWithLines(command.ReceiptId);
            if (receipt == null)
                return result.Failed("سند یافت نشد.");

            try
            {
                receipt.RejectLine(command.LineId, command.Reason, _authHelper.CurrentAccountId());
                _receiptRepository.SaveChanges();
                return result.Succeeded("خط رد شد.");
            }
            catch (System.Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(CancelReceiptCommand command)
        {
            var result = new OperationResult();
            var receipt = _receiptRepository.Get(command.ReceiptId);
            if (receipt == null)
                return result.Failed("سند یافت نشد.");

            if (receipt.Status == ReceiptStatus.Completed && !IsSystemOrOrgAdmin())
                return result.Failed("لغو سند تکمیل‌شده فقط برای ادمین مجاز است.");

            if (!IsSystemAdmin() &&
                receipt.OrganizationId != _authHelper.CurrentAccountOrganizationId())
                return result.Failed("دسترسی غیرمجاز.");

            try
            {
                receipt.Cancel(
                    _authHelper.CurrentAccountId(),
                    allowCancelCompleted: IsSystemOrOrgAdmin());

                _receiptRepository.SaveChanges();
                return result.Succeeded("سند لغو شد.");
            }
            catch (System.Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public ReceiptDto Get(long id)
        {
            var receipt = _receiptRepository.GetWithLines(id);
            return receipt == null ? null : Map(receipt);
        }

        public List<ReceiptDto> Search(SearchReceiptQuery query)
        {
            query ??= new SearchReceiptQuery();
            long? orgId = query.OrganizationId;

            if (!IsSystemAdmin())
                orgId = _authHelper.CurrentAccountOrganizationId();

            ReceiptStatus? status = query.Status.HasValue
                ? (ReceiptStatus)query.Status.Value
                : null;

            //return _receiptRepository
            //    .Search(orgId, query.StoreId, status, query.Number)
            //    .Select(Map)
            //    .ToList();
            var list = _receiptRepository.Search(orgId, query.StoreId, status, query.Number);

            var storeIds = list.Select(x => x.StoreId).Distinct().ToList();
            var stores = _storeApplication.Search(new StoreSearchModel()) // یا GetByIds
                ?? new();

            var storeMap = stores.ToDictionary(s => s.Id, s => $"{s.Code} - {s.Name}");

            var dtos = new List<ReceiptDto>();
            foreach (var x in list)
            {
                var dto = Map(x, storeMap);

                // خطوط Rejected
                dto.HasRejectedLine = x.Lines != null &&
                    x.Lines.Any(l => l.Status == ReceiptLineStatus.Rejected);

                // بازرسی‌های این سند
                var inspections = _inspectionResultRepository.GetByReceipt(x.Id)
                                  ?? new List<ReceivingInspectionResult>();

                // اولویت: باز بودن → بعد آخرین از نظر Id
                var open = inspections.FirstOrDefault(i =>
                    i.Status == InspectionStatus.Pending
                    || i.Status == InspectionStatus.InProgress
                    || i.Status == InspectionStatus.NeedsMoreInspection);

                var last = open ?? inspections.OrderByDescending(i => i.Id).FirstOrDefault();

                dto.InspectionStatus = last?.Status.ToString() ?? "—";
                dto.OpenInspectionResultId = open?.Id;

                dtos.Add(dto);
            }

            return dtos;
        }

        private ReceiptDto Map(Receipt x, IReadOnlyDictionary<long, string> storeNames = null)
        {
            storeNames ??= new Dictionary<long, string>();
            storeNames.TryGetValue(x.StoreId, out var storeName);

            return new ReceiptDto
            {
                Id = x.Id,
                Number = x.Number,
                OrganizationId = x.OrganizationId,
                StoreId = x.StoreId,
                StoreName = storeName ?? x.StoreId.ToString(),
                Status = x.Status.ToString(),
                SupplierName = x.SupplierName,
                ReferenceDoc = x.ReferenceDoc,
                ReceivedAt = x.ReceivedAt,
                Note = x.Note,
                IsActive = x.IsActive,
                Lines = x.Lines?.Select(l => new ReceiptLineDto
                {
                    Id = l.Id,
                    LineNo = l.LineNo,
                    PartId = l.PartId,
                    PartNumber = l.PartNumber,
                    QtyExpected = l.QtyExpected,
                    QtyAccepted = l.QtyAccepted,
                    Unit = l.Unit,
                    SerialNumber = l.SerialNumber,
                    BatchNumber = l.BatchNumber,
                    Status = l.Status.ToString(),
                    TargetZoneId = l.TargetZoneId
                }).ToList() ?? new()
            };
        }

        public ReceiptDetailsDto GetDetails(long id)
        {
            var receipt = _receiptRepository.Get(id); // یا GetWithLines
            if (receipt == null) return null;

            return new ReceiptDetailsDto
            {
                Id = receipt.Id,
                Number = receipt.Number,
                OrganizationId = receipt.OrganizationId,
                StoreId = receipt.StoreId,
                SupplierName = receipt.SupplierName,
                ReferenceDoc = receipt.ReferenceDoc,
                Note = receipt.Note,
                Status = receipt.Status.ToString()
            };
        }

        public OperationResult Edit(EditReceiptCommand command)
        {
            var result = new OperationResult();
            var receipt = _receiptRepository.Get(command.Id);
            if (receipt == null)
                return result.Failed("سند یافت نشد.");

            var isSystemAdmin = _authHelper.CurrentAccountIsAdmin();
            var isOrgAdmin = _authHelper.CurrentAccountIsOrganizationAdmin();
            var orgId = _authHelper.CurrentAccountOrganizationId();

            if (!isSystemAdmin)
            {
                if (orgId != receipt.OrganizationId)
                    return result.Failed("دسترسی به این سند ندارید.");
                if (!isOrgAdmin && receipt.Status != ReceiptStatus.Draft && receipt.Status != ReceiptStatus.InInspection)
                    return result.Failed("فقط در وضعیت Draft یا InInspection قابل ویرایش است.");
            }

            var allowWhenCompleted = isSystemAdmin;

            // یکتایی Number در همان سازمان (اگر عوض شده)
            var number = string.IsNullOrWhiteSpace(command.Number)
                ? receipt.Number
                : command.Number.Trim().ToUpperInvariant();

            if (!string.Equals(number, receipt.Number, StringComparison.OrdinalIgnoreCase)
                && _receiptRepository.ExistsNumber(number, receipt.OrganizationId, command.Id))
                return result.Failed("شماره سند تکراری است.");

            // غیر ادمین کل حق عوض کردن Number را ندارد (اختیاری)
            if (!isSystemAdmin)
                number = receipt.Number;

            try
            {
                receipt.EditHeader(
                    number,
                    command.StoreId,
                    command.SupplierName,
                    command.ReferenceDoc,
                    command.Note,
                    allowWhenCompleted);

                _receiptRepository.SaveChanges();
                return result.Succeeded("سند به‌روز شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }
    }
}