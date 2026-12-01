
using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.InventoryItem.DTOs;
using PartManagement.Application.Contracts.Inventory.Issue;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Inventory.Services
{
    public class InventoryIssueGuard : IInventoryIssueGuard
    {
        private readonly IStoreRepository _storeRepository;
        private readonly IAuthHelper _authHelper;

        public InventoryIssueGuard(
            IStoreRepository storeRepository,
            IAuthHelper authHelper)
        {
            _storeRepository = storeRepository;
            _authHelper = authHelper;
        }

        public bool CanIssue(InventoryItem item, out string reason, out bool usedOverride)
        {
            reason = null;
            usedOverride = false;

            if (item == null)
            {
                reason = "موجودی یافت نشد.";
                return false;
            }

            if (!item.NeedsPutaway)
                return true;

            var store = _storeRepository.GetWithDetails(item.StoreId ?? 0);
            var enf = store?.ReceivingPolicy?.PutawayAfterReceipt
                      ?? PutawayEnforcement.Off;

            // فقط Mandatory بلاک سخت دارد
            if (enf != PutawayEnforcement.Mandatory)
                return true;

            // ---- Override ----
            if (CanOverridePendingPutaway())
            {
                usedOverride = true;
                return true;
            }

            reason =
                "چیدمان این قلم اجباری است و هنوز انجام نشده. " +
                "برای خروج به دسترسی Override یا تکمیل Putaway نیاز است.";
            return false;
        }


        private bool CanOverridePendingPutaway()
        {
            if (_authHelper.CurrentAccountIsAdmin())
                return true;

            if (_authHelper.CurrentAccountIsOrganizationAdmin())
                return true;

            // نام پرمیشن را با سیستم Roles خودت یکی کن
            return false; /*_authHelper.HasPermission("Inventory_IssueOverridePendingPutaway");*/
        }
    }
}
