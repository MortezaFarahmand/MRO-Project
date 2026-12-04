using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Transfer;
using PartManagement.Application.Contracts.Inventory.Transfer.Commands;
using PartManagement.Application.Contracts.Inventory.Transfer.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.InventoryAgg.TransferAgg;
using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PartManagement.Application.Inventory
{
    public class StockTransferApplication : IStockTransferApplication
    {
        private readonly IStockTransferRepository _transferRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IStockMovementRepository _movementRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IDocumentNumberGenerator _documentNumberGenerator;

        public StockTransferApplication(
            IStockTransferRepository transferRepository,
            IInventoryItemRepository itemRepository,
            IStockMovementRepository movementRepository,
            IStoreRepository storeRepository,
            IAuthHelper authHelper,
            IDocumentNumberGenerator documentNumberGenerator)
        {
            _transferRepository = transferRepository;
            _itemRepository = itemRepository;
            _movementRepository = movementRepository;
            _storeRepository = storeRepository;
            _authHelper = authHelper;
            _documentNumberGenerator = documentNumberGenerator;
        }

        public OperationResult Create(CreateTransferCommand command)
        {
            var result = new OperationResult();
            if (command.Lines == null || !command.Lines.Any())
                return result.Failed("حداقل یک خط لازم است.");

            if (command.FromStoreId == command.ToStoreId)
                return result.Failed("انبار مبدأ و مقصد نباید یکی باشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                var orgId = _authHelper.CurrentAccountOrganizationId() ?? 0;
                var number = _documentNumberGenerator.Next("TR", _authHelper.CurrentAccountOrganizationId());

                var transfer = StockTransfer.Create(
                    number, orgId,
                    command.FromStoreId, command.ToStoreId,
                    userId, command.Note ?? string.Empty);

                foreach (var line in command.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                    if (item.StoreId != command.FromStoreId)
                        return result.Failed($"قلم {item.Id} متعلق به انبار مبدأ نیست.");

                    if (item.NeedsPutaway)
                        return result.Failed($"قلم {item.Id} منتظر Putaway است.");

                    var qty = line.Quantity <= 0 ? 1 : line.Quantity;
                    if (!string.IsNullOrWhiteSpace(item.SerialNumber))
                        qty = 1;

                    transfer.AddLine(StockTransferLine.Create(
                        item.Id, 
                        item.PartId, 
                        qty,
                        item.SerialNumber ?? string.Empty,
                        item.BatchNumber ?? string.Empty));
                }

                _transferRepository.Create(transfer);
                _transferRepository.SaveChanges();
                return result.Succeeded("پیش‌نویس انتقال ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Ship(ShipTransferCommand command)
        {
            var result = new OperationResult();
            var transfer = _transferRepository.GetWithLines(command.TransferId);
            if (transfer == null)
                return result.Failed("سند انتقال یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                transfer.Ship(userId);

                foreach (var line in transfer.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed("موجودی یافت نشد.");

                    item.MarkInTransit(transfer.ToStoreId);
                    var number = $"SHIP-{transfer.Number}-{line.InventoryItemId}";

                    var movement = StockMovement.CreateTransfer(
                        number,
                        line.PartId,
                        transfer.FromStoreId,
                        transfer.ToStoreId,
                        line.Quantity,
                        line.SerialNumber ?? string.Empty,
                        line.BatchNumber ?? string.Empty,
                        line.InventoryItemId,
                        transfer.OrganizationId,
                        transfer.Id,
                        "StockTransfer",
                        $"Transfer-Ship → from: {transfer.FromStoreId} to: {transfer.ToStoreId}",
                        userId);

                    _movementRepository.Create(movement);
                }

                _transferRepository.SaveChanges();
                _itemRepository.SaveChanges();
                _movementRepository.SaveChanges();
                return result.Succeeded("ارسال ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Receive(ReceiveTransferCommand command)
        {
            var result = new OperationResult();
            var transfer = _transferRepository.GetWithLines(command.TransferId);
            if (transfer == null)
                return result.Failed("سند انتقال یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                var dest = _storeRepository.GetWithDetails(transfer.ToStoreId)
                           ?? _storeRepository.Get(transfer.ToStoreId);

                var needsPutaway = dest?.ReceivingPolicy?.PutawayAfterReceipt
                                   != PutawayEnforcement.Off;

                transfer.Receive(userId);

                foreach (var line in transfer.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed("موجودی یافت نشد.");

                    item.ReceiveFromTransfer(transfer.ToStoreId, needsPutaway);
                    var number = $"RCV-{transfer.Number}-{line.InventoryItemId}";

                    var movement = StockMovement.CreateTransfer(
                        number,
                        line.PartId,
                        transfer.FromStoreId,
                        transfer.ToStoreId,
                        line.Quantity,
                        line.SerialNumber ?? string.Empty,
                        line.BatchNumber ?? string.Empty,
                        line.InventoryItemId,
                        transfer.OrganizationId,
                        transfer.Id,
                        "StockTransfer",
                        $"Transfer-Receive → from: {transfer.FromStoreId} to: {transfer.ToStoreId}",
                        userId);

                    _movementRepository.Create(movement);
                }

                _transferRepository.SaveChanges();
                _itemRepository.SaveChanges();
                _movementRepository.SaveChanges();
                return result.Succeeded("دریافت در مقصد ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(CancelTransferCommand command)
        {
            var result = new OperationResult();
            var transfer = _transferRepository.GetWithLines(command.TransferId);
            if (transfer == null)
                return result.Failed("سند یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();

                if (transfer.Status == StockTransferStatus.InTransit)
                {
                    foreach (var line in transfer.Lines)
                    {
                        var item = _itemRepository.Get(line.InventoryItemId);
                        if (item != null && item.Status == InventoryStatus.InTransit)
                        {
                            // برگشت ساده به انبار مبدأ
                            item.ReceiveFromTransfer(transfer.FromStoreId, needsPutaway: false);
                        }
                    }
                }

                transfer.Cancel(userId);
                _transferRepository.SaveChanges();
                _itemRepository.SaveChanges();
                return result.Succeeded("انتقال لغو شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public List<TransferDto> Search(
            long? fromStoreId, long? toStoreId, StockTransferStatus? status)
        {
            var list = _transferRepository.Search(fromStoreId, toStoreId, status) ?? new();
            return list.Select(Map).ToList();
        }

        public TransferDto GetDetails(long id)
        {
            var entity = _transferRepository.GetWithLines(id);
            return entity == null ? null : Map(entity);
        }

        private static TransferDto Map(StockTransfer x)
        {
            return new TransferDto
            {
                Id = x.Id,
                Number = x.Number,
                FromStoreId = x.FromStoreId,
                ToStoreId = x.ToStoreId,
                Status = x.Status,
                StatusTitle = x.Status.ToString(),
                Note = x.Note,
                ShippedAt = x.ShippedAt,
                ReceivedAt = x.ReceivedAt,
                Lines = x.Lines?.Select(l => new TransferLineDto
                {
                    InventoryItemId = l.InventoryItemId,
                    PartId = l.PartId,
                    Quantity = l.Quantity,
                    SerialNumber = l.SerialNumber,
                    BatchNumber = l.BatchNumber
                }).ToList() ?? new List<TransferLineDto>()
            };
        }
    }
}