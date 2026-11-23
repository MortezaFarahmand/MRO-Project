using _0_Framework.Application;
using _0_Framework.Domain;
using PartManagement.Application.Contracts.Part.Commands;
using PartManagement.Domain.PartAgg;

namespace PartManagement.Application.Part.CommandHandlers
{
    public class CreatePartCommandHandler
    {
        private readonly IPartRepository _partRepository;
        private readonly IDomainEventDispatcher _dispatcher;
        private readonly IAuthHelper _authHelper; // یا ICurrentUser

        public CreatePartCommandHandler(
            IPartRepository partRepository,
            IDomainEventDispatcher dispatcher,
            IAuthHelper authHelper)
        {
            _partRepository = partRepository;
            _dispatcher = dispatcher;
            _authHelper = authHelper;
        }

        public OperationResult Handle(CreatePartCommand command)
        {
            var result = new OperationResult();
            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var currentOrgId = _authHelper.CurrentAccountOrganizationId();
            var currentUserId = _authHelper.CurrentAccountId();

            // غیر ادمین: اجبار سازمان خودش و عدم Global
            if (!isAdmin)
            {
                command.IsGlobal = false;
                command.OwnerOrganizationId = currentOrgId;
            }

            if (command.IsGlobal && !isAdmin)
                return result.Failed("فقط ادمین سیستم می‌تواند قطعه را Global ثبت کند.");

            if (!command.IsGlobal && !command.OwnerOrganizationId.HasValue)
                return result.Failed("سازمان مالک برای قطعه غیرGlobal الزامی است.");

            // یکتایی در محدوده
            if (_partRepository.ExistsInScope(
                    command.PartNumber,
                    command.IsGlobal,
                    command.OwnerOrganizationId))
            {
                return result.Failed(command.IsGlobal
                    ? "این Part Number به‌صورت Global قبلاً ثبت شده است."
                    : "این Part Number برای این سازمان قبلاً ثبت شده است.");
            }

            var part = PartManagement.Domain.PartAgg.Part.Create(
                command.PartNumber,
                command.Description,
                command.Keyword,
                command.Specification,
                command.ControlType,
                command.IsGlobal,
                command.OwnerOrganizationId,
                currentUserId,
                command.Note);

            // اگر Create دامنه Specification ندارد، بعداً با Edit/Set پر کن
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

            _partRepository.Create(part);
            _partRepository.SaveChanges();

            part.RaiseCreatedEvent();
            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return result.Succeeded("قطعه با موفقیت ثبت شد");
        }
    }
}