using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Scrap;
using PartManagement.Application.Contracts.Inventory.Scrap.Commands;
using PartManagement.Application.Contracts.Inventory.Scrap.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;
using PartManagement.Domain.InventoryAgg.ScrapAgg;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;

namespace PartManagement.Application.Inventory
{
    public class StockScrapApplication : IStockScrapApplication
    {
        private readonly IStockScrapRepository _scrapRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IStockMovementRepository _movementRepository;
        private readonly IDocumentNumberGenerator _documentNumberGenerator;
        private readonly IAuthHelper _authHelper;

        public StockScrapApplication(
            IStockScrapRepository scrapRepository,
            IInventoryItemRepository itemRepository,
            IStockMovementRepository movementRepository,
            IDocumentNumberGenerator documentNumberGenerator,
            IAuthHelper authHelper)
        {
            _scrapRepository = scrapRepository;
            _itemRepository = itemRepository;
            _movementRepository = movementRepository;
            _documentNumberGenerator = documentNumberGenerator;
            _authHelper = authHelper;
        }

        public OperationResult Create(CreateScrapCommand command)
        {
            var result = new OperationResult();

            if (command == null)
                return result.Failed("دستور نامعتبر است.");

            if (command.StoreId <= 0)
                return result.Failed("انبار الزامی است.");

            if (command.Lines == null || command.Lines.Count == 0)
                return result.Failed("حداقل یک خط اسقاط لازم است.");

            try
            {
                var organizationId = _authHelper.CurrentAccountOrganizationId() ?? 0;
                var number = _documentNumberGenerator.Next("SC", _authHelper.CurrentAccountOrganizationId());

                var scrap = StockScrap.Create(
                    number,
                    organizationId,
                    command.StoreId,
                    command.Reason,
                    command.Note ?? string.Empty );

                foreach (var line in command.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                    if (item.StoreId != command.StoreId)
                        return result.Failed($"قلم {item.Id} متعلق به انبار انتخاب‌شده نیست.");

                    if (item.Status == InventoryStatus.Scrapped)
                        return result.Failed($"قلم {item.Id} قبلاً اسقاط شده است.");

                    var qty = line.Quantity;
                    if (qty <= 0)
                        qty = 1;

                    if (!string.IsNullOrWhiteSpace(item.SerialNumber))
                        qty = item.Quantity ?? 1;

                    scrap.AddLine(StockScrapLine.Create(
                        item.Id,
                        item.PartId,
                        qty,
                        item.SerialNumber ?? string.Empty,
                        item.BatchNumber ?? string.Empty));
                }

                _scrapRepository.Create(scrap);
                _scrapRepository.SaveChanges();
                return result.Succeeded("پیش‌نویس اسقاط ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Confirm(ConfirmScrapCommand command)
        {
            var result = new OperationResult();

            if (command == null || command.ScrapId <= 0)
                return result.Failed("شناسه سند نامعتبر است.");

            var scrap = _scrapRepository.GetWithLines(command.ScrapId);
            if (scrap == null)
                return result.Failed("سند اسقاط یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                scrap.Confirm(userId);

                foreach (var line in scrap.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                    item.Scrap(line.Quantity);
                    var number = $"{scrap.Number}-{line.InventoryItemId}";

                    var movement = StockMovement.CreateScrap(
                        number,
                        line.PartId,
                        scrap.StoreId,
                        line.Quantity,
                        line.SerialNumber ?? string.Empty,
                        line.BatchNumber ?? string.Empty,
                        line.InventoryItemId,
                        scrap.OrganizationId,
                        scrap.Id,
                        "StockScrap",
                        $"Scrap reason={scrap.Reason}; {scrap.Note}",
                        userId);

                    _movementRepository.Create(movement);
                }

                _scrapRepository.SaveChanges();
                _itemRepository.SaveChanges();
                _movementRepository.SaveChanges();

                return result.Succeeded("اسقاط تأیید شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(CancelScrapCommand command)
        {
            var result = new OperationResult();

            if (command == null || command.ScrapId <= 0)
                return result.Failed("شناسه سند نامعتبر است.");

            var scrap = _scrapRepository.Get(command.ScrapId);
            if (scrap == null)
                return result.Failed("سند اسقاط یافت نشد.");

            try
            {
                scrap.Cancel(_authHelper.CurrentAccountId());
                _scrapRepository.SaveChanges();
                return result.Succeeded("سند اسقاط لغو شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public List<ScrapDto> Search(long? storeId, StockScrapStatus? status)
        {
            var list = _scrapRepository.Search(storeId, status) ?? new List<StockScrap>();
            return list.Select(Map).ToList();
        }

        public ScrapDto GetDetails(long id)
        {
            var entity = _scrapRepository.GetWithLines(id);
            if (entity == null)
                return null;
            return Map(entity);
        }

        private static ScrapDto Map(StockScrap entity)
        {
            return new ScrapDto
            {
                Id = entity.Id,
                Number = entity.Number,
                StoreId = entity.StoreId,
                Status = entity.Status,
                StatusTitle = entity.Status.ToString(),
                Reason = entity.Reason,
                ReasonTitle = entity.Reason.ToString(),
                Note = entity.Note,
                ConfirmedAt = entity.ConfirmedAt,
                Lines = entity.Lines == null
                    ? new List<ScrapLineDto>()
                    : entity.Lines.Select(l => new ScrapLineDto
                    {
                        InventoryItemId = l.InventoryItemId,
                        PartId = l.PartId,
                        Quantity = l.Quantity,
                        SerialNumber = l.SerialNumber,
                        BatchNumber = l.BatchNumber
                    }).ToList()
            };
        }
    }
}