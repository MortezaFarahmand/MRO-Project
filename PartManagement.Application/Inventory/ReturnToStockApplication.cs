using _0_Framework.Application;
using BasicDataManagement.Infrastructure.EFCore.Repository.DocumentSequence;
using PartManagement.Application.Contracts.Inventory.Issue;
using PartManagement.Application.Contracts.Inventory.Return;
using PartManagement.Application.Contracts.Inventory.Return.Commands;
using PartManagement.Application.Contracts.Inventory.Return.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

public class ReturnToStockApplication : IReturnToStockApplication
{
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IStockMovementRepository _movementRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IAuthHelper _authHelper;
    private readonly IDocumentNumberGenerator _documentNumberGenerator;

    public ReturnToStockApplication(
        IInventoryItemRepository itemRepository,
        IStockMovementRepository movementRepository,
        IStoreRepository storeRepository,
        IAuthHelper authHelper,
        IDocumentNumberGenerator documentNumberGenerator)
    {
        _itemRepository = itemRepository;
        _movementRepository = movementRepository;
        _storeRepository = storeRepository;
        _authHelper = authHelper;
        _documentNumberGenerator = documentNumberGenerator;
    }


    public OperationResult Return(ReturnToStockCommand command)
    {
        var result = new OperationResult();
        var item = _itemRepository.Get(command.InventoryItemId);
        if (item == null)
            return result.Failed("موجودی یافت نشد.");

        try
        {
            var storeId = command.StoreId ?? item.StoreId;
            item.ReturnToStock(command.Quantity, storeId);

            var putaway = command.RequirePutaway;
            if (!putaway && storeId.HasValue)
            {
                var store = _storeRepository.GetWithDetails(storeId.Value);
                putaway = store?.ReceivingPolicy?.PutawayAfterReceipt
                          != PutawayEnforcement.Off;
            }

            if (putaway)
                item.MarkNeedsPutaway(true);

            var movementNumber = _documentNumberGenerator.Next("RT", _authHelper.CurrentAccountOrganizationId());
            var movement = StockMovement.CreateReturnToStock(
                movementNumber,
                item.PartId,
                storeId ?? 0,
                command.Quantity,
                item.SerialNumber ?? "",
                item.BatchNumber ?? "",
                item.Id,
                item.OwnerOrganizationId,
                relatedDocumentId: null,
                relatedDocumentType: command.SourceType ?? "Manual",
                command.Note ?? "",
                _authHelper.CurrentAccountId());

            // اگر CreateReturnToStock نداری: همان Create با MovementType.ReturnToStock

            _movementRepository.Create(movement);
            _itemRepository.SaveChanges();
            _movementRepository.SaveChanges();

            return result.Succeeded("برگشت به انبار ثبت شد.");
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }

    public List<ReturnableItemDto> GetReturnableItems(long? storeId)
    {
        var items = _itemRepository.GetReturnable(storeId) ?? new();
        return items.Select(x => new ReturnableItemDto
        {
            InventoryItemId = x.Id,
            PartId = x.PartId,
            PartNumber = x.Part?.PartNumber,
            SerialNumber = x.SerialNumber,
            BatchNumber = x.BatchNumber,
            Quantity = x.Quantity ?? 0,
            Status = x.Status.ToString(),
            StoreId = x.StoreId,
            AircraftId = x.AircraftId
        }).ToList();
    }
}
