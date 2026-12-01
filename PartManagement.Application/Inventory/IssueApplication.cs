using _0_Framework.Application;
using OrganizationManagement.Domain.OrganizationAgg;
using PartManagement.Application.Contracts.Inventory.Issue;
using PartManagement.Application.Contracts.Inventory.Issue.Commands;
using PartManagement.Application.Contracts.Inventory.Issue.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.PartAgg;

public class IssueApplication : IIssueApplication
{
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IInventoryIssueGuard _issueGuard;
    private readonly IStockMovementRepository _movementRepository;
    private readonly IAuthHelper _authHelper;
    private readonly IDocumentNumberGenerator _documentNumberGenerator;

    public IssueApplication(
        IInventoryItemRepository itemRepository,
        IInventoryIssueGuard issueGuard,
        IStockMovementRepository movementRepository,
        IAuthHelper authHelper,
        IDocumentNumberGenerator documentNumberGenerator)
    {
        _itemRepository = itemRepository;
        _issueGuard = issueGuard;
        _movementRepository = movementRepository;
        _authHelper = authHelper;
        _documentNumberGenerator = documentNumberGenerator;
    }

    public bool CanIssueItem(long inventoryItemId, out string reason, out bool requiresOverride)
    {
        requiresOverride = false;
        reason = null;

        var item = _itemRepository.Get(inventoryItemId);
        if (item == null)
        {
            reason = "موجودی یافت نشد.";
            return false;
        }

        return _issueGuard.CanIssue(item, out reason, out requiresOverride);
    }

    public OperationResult Issue(IssueCommand command)
    {
        var result = new OperationResult();
        var item = _itemRepository.Get(command.InventoryItemId);
        if (item == null)
            return result.Failed("موجودی یافت نشد.");

        if (!_issueGuard.CanIssue(item, out var reason, out var usedOverride))
            return result.Failed(reason);

        if (usedOverride
            && string.IsNullOrWhiteSpace(command.OverrideReason)
            && !_authHelper.CurrentAccountIsAdmin())
        {
            return result.Failed("دلیل Override الزامی است.");
        }

        try
        {
            item.Issue(command.Quantity, command.Purpose);

            var note = command.Note ?? string.Empty;
            if (usedOverride)
                note = $"{note} | Override pending putaway: {command.OverrideReason}".Trim();

            var movementNumber = _documentNumberGenerator.Next("IS");

            if (!item.StoreId.HasValue && !command.StoreId.HasValue)
                return result.Failed("انبار قلم مشخص نیست.");

            var fromStoreId = command.StoreId ?? item.StoreId.Value;

            var movement = StockMovement.CreateIssue(
                movementNumber,
                item.PartId,
                fromStoreId,
                command.Quantity,
                item.SerialNumber ?? string.Empty,
                item.BatchNumber ?? string.Empty,
                item.Id,
                item.OwnerOrganizationId,
                relatedDocumentId: command.ToWorkOrderId,      // یا null
                relatedDocumentType: command.ToWorkOrderId.HasValue ? "WorkOrder" : "Issue",
                note,
                _authHelper.CurrentAccountId());

            _movementRepository.Create(movement);
            _itemRepository.SaveChanges();
            _movementRepository.SaveChanges();

            return result.Succeeded("خروج ثبت شد.");
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }

    public OperationResult IssueBatch(IList<IssueLineInput> lines, string note)
    {
        var result = new OperationResult();
        if (lines == null || lines.Count == 0)
            return result.Failed("حداقل یک خط لازم است.");

        foreach (var line in lines)
        {
            var one = Issue(new IssueCommand
            {
                InventoryItemId = line.InventoryItemId,
                Quantity = line.Quantity,
                OverrideReason = line.OverrideReason,
                Note = note
            });
            if (!one.IsSucceeded)
                return one;
        }

        return result.Succeeded("خروج گروهی ثبت شد.");
    }


    public List<IssueCandidateDto> GetIssuableItems(long? storeId)
    {
        long? orgId = null;
        if (!_authHelper.CurrentAccountIsAdmin())
            orgId = _authHelper.CurrentAccountOrganizationId();

        // متد Repository: InStock (+ فیلتر store/org)
        var items = _itemRepository.GetIssuable(storeId, orgId) ?? new List<InventoryItem>();

        var list = new List<IssueCandidateDto>();
        foreach (var item in items)
        {
            var can = _issueGuard.CanIssue(item, out var reason, out var usedOverride);
            // blocked = نمی‌تواند و Override هم ندارد
            var blocked = !can;
            list.Add(MapToCandidate(item, blocked, blocked ? reason : null));
        }

        return list;
    }

    private IssueCandidateDto MapToCandidate(InventoryItem item, bool blocked, string blockReason)
    {
        return new IssueCandidateDto
        {
            InventoryItemId = item.Id,
            PartId = item.PartId,
            PartNumber = item.Part?.PartNumber,
            SerialNumber = item.SerialNumber,
            BatchNumber = item.BatchNumber,
            Quantity = item.Quantity ?? 0,
            StoreId = item.StoreId ?? 0,
            ZoneId = item.ZoneId ?? item.CurrentZoneId,
            NeedsPutaway = item.NeedsPutaway,
            IssueBlockedByPutaway = blocked,
            BlockReason = blockReason
        };
    }

}