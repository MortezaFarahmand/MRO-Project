using _0_Framework.Application;
using BasicDataManagement.Infrastructure.EFCore.Repository.DocumentSequence;
using PartManagement.Application.Contracts.Inventory.Putaway;
using PartManagement.Application.Contracts.Inventory.Putaway.Commands;
using PartManagement.Application.Contracts.Inventory.Putaway.DTOs;
using PartManagement.Application.Contracts.Stock.DTOs;
using PartManagement.Application.Contracts.Stock.Putaway;
using PartManagement.Application.Stock.Services;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.PutawayAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.StockAgg.StoreAgg;

public class PutawayApplication : IPutawayApplication
{
    private readonly IPutawayRepository _putawayRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IStockMovementRepository _movementRepository;
    private readonly IStoreZoneRepository _zoneRepository;
    private readonly IPutawayService _putawayService;
    private readonly IAuthHelper _authHelper;
    private readonly IDocumentNumberGenerator _documentNumberGenerator;

    public PutawayApplication(
        IPutawayRepository putawayRepository,
        IInventoryItemRepository itemRepository,
        IStockMovementRepository movementRepository,
        IStoreZoneRepository zoneRepository,
        IPutawayService putawayService,
        IAuthHelper authHelper,
        IDocumentNumberGenerator documentNumberGenerator)
    {
        _putawayRepository = putawayRepository;
        _itemRepository = itemRepository;
        _movementRepository = movementRepository;
        _zoneRepository = zoneRepository;
        _putawayService = putawayService;
        _authHelper = authHelper;
        _documentNumberGenerator = documentNumberGenerator;
    }


    public List<PutAwayCandidateDto> GetCandidates(long? storeId)
    {
        var orgId = _authHelper.CurrentAccountIsAdmin()
            ? (long?)null
            : _authHelper.CurrentAccountOrganizationId();

        var items = _itemRepository.GetPendingPutaway(storeId, orgId) ?? new();

        return items.Select(x => new PutAwayCandidateDto
        {
            InventoryItemId = x.Id,
            PartId = x.PartId,
            SerialNumber = x.SerialNumber,
            BatchNumber = x.BatchNumber,
            Quantity = x.Quantity ?? 0,
            StoreId = x.StoreId ?? 0,
            CurrentZoneId = x.ZoneId ?? x.CurrentZoneId
        }).ToList();
    }

    public OperationResult Create(CreatePutawayCommand command)
    {
        var result = new OperationResult();
        var userId = _authHelper.CurrentAccountId();
        var orgId = _authHelper.CurrentAccountOrganizationId() ?? 0;

        if (command.Lines == null || !command.Lines.Any())
            return result.Failed("حداقل یک خط لازم است.");

        var movementNumber = _documentNumberGenerator.Next("PA", _authHelper.CurrentAccountOrganizationId());

        try
        {
            var putaway = Putaway.Create(
                number: movementNumber,
                organizationId: orgId,
                storeId: command.StoreId,
                userId: userId,
                sourceType: command.SourceType ?? "Receipt",
                sourceDocumentId: command.SourceDocumentId,
                receiptId: command.ReceiptId,
                note: command.Note);

            foreach (var line in command.Lines)
            {
                var item = _itemRepository.Get(line.InventoryItemId);
                if (item == null)
                    return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                var zone = _zoneRepository.Get(line.ToZoneId);
                if (zone == null || zone.StoreId != command.StoreId)
                    return result.Failed("زون مقصد نامعتبر است.");

                putaway.AddLine(PutawayLine.Create(
                    line.InventoryItemId,
                    item.PartId,
                    item.Quantity ?? 1,
                    item.ZoneId ?? item.CurrentZoneId,
                    line.ToZoneId,
                    item.SerialNumber,
                    item.BatchNumber,
                    line.UsedSystemSuggestion,
                    line.SuggestedZoneId));
            }

            _putawayRepository.Create(putaway);
            _putawayRepository.SaveChanges();
            return result.Succeeded("پیش‌نویس چیدمان ثبت شد.");
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }

    public OperationResult Confirm(ConfirmPutawayCommand command)
    {
        var result = new OperationResult();
        var putaway = _putawayRepository.GetWithLines(command.PutawayId);
        if (putaway == null)
            return result.Failed("سند چیدمان یافت نشد.");

        var userId = _authHelper.CurrentAccountId();

        try
        {
            putaway.Confirm(userId);

            foreach (var line in putaway.Lines)
            {
                var item = _itemRepository.Get(line.InventoryItemId);
                if (item == null)
                    return result.Failed("موجودی یافت نشد.");

                item.PutAway(line.ToZoneId, line.FromZoneId, userId);

                var movement = StockMovement.CreatePutaway(
                    organizationId: putaway.OrganizationId,
                    storeId: putaway.StoreId,
                    partId: line.PartId,
                    inventoryItemId: line.InventoryItemId,
                    quantity: line.Quantity,
                    serialNumber: line.SerialNumber,
                    batchNumber: line.BatchNumber,
                    fromZoneId: line.FromZoneId,
                    toZoneId: line.ToZoneId,
                    relatedDocumentId: putaway.Id,
                    note: putaway.Note,
                    createdBy: userId);

                _movementRepository.Create(movement);
            }

            _putawayRepository.SaveChanges();
            return result.Succeeded("چیدمان تأیید شد.");
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }

    public OperationResult Cancel(CancelPutawayCommand command)
    {
        var result = new OperationResult();
        var putaway = _putawayRepository.Get(command.PutawayId);
        if (putaway == null)
            return result.Failed("سند یافت نشد.");

        try
        {
            putaway.Cancel(_authHelper.CurrentAccountId());
            _putawayRepository.SaveChanges();
            return result.Succeeded("لغو شد.");
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }

    public PutawayResultDto Suggest(long inventoryItemId)
    {
        var item = _itemRepository.GetWithPart(inventoryItemId);
        if (item == null)
            return PutawayResultDto.Fail("موجودی یافت نشد.");

        if (!item.StoreId.HasValue)
            return PutawayResultDto.Fail("انبار مشخص نیست.");

        var request = PutawayRequestFactory.FromInventoryItem(item);
        return _putawayService.Suggest(request);
    }

    public OperationResult CreateAndConfirm(CreatePutawayCommand command)
    {
        var result = new OperationResult();
        var userId = _authHelper.CurrentAccountId();
        var orgId = _authHelper.CurrentAccountOrganizationId() ?? 0;

        if (command.Lines == null || !command.Lines.Any())
            return result.Failed("حداقل یک خط لازم است.");

        try
        {
            var putaway = Putaway.Create(
                null,
                orgId,
                command.StoreId,
                userId,
                command.SourceType ?? "Manual",
                command.SourceDocumentId,
                command.ReceiptId,
                command.Note);

            foreach (var line in command.Lines)
            {
                var item = _itemRepository.Get(line.InventoryItemId);
                if (item == null)
                    return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                var zone = _zoneRepository.Get(line.ToZoneId);
                if (zone == null || zone.StoreId != command.StoreId)
                    return result.Failed("زون مقصد نامعتبر است.");

                putaway.AddLine(PutawayLine.Create(
                    line.InventoryItemId,
                    item.PartId,
                    item.Quantity ?? 1,
                    item.ZoneId ?? item.CurrentZoneId,
                    line.ToZoneId,
                    item.SerialNumber,
                    item.BatchNumber,
                    line.UsedSystemSuggestion,
                    line.SuggestedZoneId));
            }

            _putawayRepository.Create(putaway);
            _putawayRepository.SaveChanges(); // Id می‌گیرد

            // ---- Confirm فوری ----
            putaway.Confirm(userId);

            foreach (var line in putaway.Lines)
            {
                var item = _itemRepository.Get(line.InventoryItemId);
                if (item == null)
                    return result.Failed("موجودی یافت نشد.");

                item.PutAway(line.ToZoneId, line.FromZoneId, userId);

                var movement = StockMovement.CreatePutaway(
                    putaway.OrganizationId,
                    putaway.StoreId,
                    line.PartId,
                    line.InventoryItemId,
                    line.Quantity,
                    line.SerialNumber,
                    line.BatchNumber,
                    line.FromZoneId,
                    line.ToZoneId,
                    putaway.Id,
                    putaway.Note,
                    userId);

                _movementRepository.Create(movement);
            }

            _putawayRepository.SaveChanges();
            _itemRepository.SaveChanges();
            _movementRepository.SaveChanges();

            return result.Succeeded("چیدمان انجام شد.");
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }
}