using _0_Framework.Application;
using _0_Framework.Domain;
using PartManagement.Application.Contracts.Part.Commands;
using PartManagement.Domain.PartAgg;

namespace PartManagement.Application.Part.CommandHandlers
{
    public class EditPartCommandHandler
    {
        private readonly IPartRepository _partRepository;
        private readonly IDomainEventDispatcher _dispatcher;
        private readonly IAuthHelper _authHelper;

        public EditPartCommandHandler(
            IPartRepository partRepository,
            IDomainEventDispatcher dispatcher,
            IAuthHelper authHelper)
        {
            _partRepository = partRepository;
            _dispatcher = dispatcher;
            _authHelper = authHelper;
        }

        public OperationResult Handle(EditPartCommand command)
        {
            var result = new OperationResult();
            var part = _partRepository.Get(command.Id);
            if (part == null)
                return result.Failed("قطعه یافت نشد");

            // اختیاری اما توصیه‌شده: غیر ادمین فقط قطعه سازمان خودش (نه دستکاری Global دیگران از طریق API)
            if (!_authHelper.CurrentAccountIsAdmin())
            {
                var orgId = _authHelper.CurrentAccountOrganizationId();
                if (part.IsGlobal)
                    return result.Failed("برای تغییر تنظیمات اختصاصی، ابتدا نسخه سازمانی بسازید (ثبت برای سازمان من).");

                if (part.OwnerOrganizationId != orgId)
                    return result.Failed("دسترسی به این قطعه مجاز نیست.");
            }

            ////////Change P/N
            if (!string.IsNullOrWhiteSpace(command.NewPartNumber))
            {
                if (!_authHelper.CurrentAccountIsAdmin())
                    return result.Failed("فقط ادمین سیستم می‌تواند Part Number را تغییر دهد.");

                var newPn = command.NewPartNumber.Trim().ToUpper();
                if (!string.Equals(part.PartNumber, newPn, StringComparison.Ordinal))
                {
                    if (_partRepository.ExistsInScope(
                            newPn, part.IsGlobal, part.OwnerOrganizationId, excludeId: part.Id))
                    {
                        return result.Failed(part.IsGlobal
                            ? "این Part Number به‌صورت Global قبلاً ثبت شده است."
                            : "این Part Number برای این سازمان قبلاً ثبت شده است.");
                    }

                    part.ChangePartNumber(newPn, _authHelper.CurrentAccountId());
                }
            }
            ///

            part.Edit(
                command.Description,
                command.Keyword,
                command.Specification,
                command.Note,
                _authHelper.CurrentAccountId());

            part.SetClassification(command.AtaChapterId, command.Keyword);
            part.SetStorageAndPhysical(
                command.WeightKg,
                command.VolumeM3,
                command.LengthCm,
                command.WidthCm,
                command.HeightCm,
                command.PreferredEnvironment,
                command.IsHazardous,
                command.IsEsdSensitive,
                command.HasShelfLife);

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return result.Succeeded();
        }

        // سیاست «Edit روی Global ممنوع برای غیر ادمین» با مدل Clone هم‌خوان است؛ اگر می‌خواهی غیر ادمین فیلدهای بی‌خطر Global را عوض کند، آن if (part.IsGlobal) را بردار.
    }
}
