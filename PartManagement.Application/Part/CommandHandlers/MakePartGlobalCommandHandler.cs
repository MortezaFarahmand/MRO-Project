using _0_Framework.Application;
using _0_Framework.Domain;
using PartManagement.Application.Contracts.Part.Commands;
using PartManagement.Domain.PartAgg;

namespace PartManagement.Application.Part.CommandHandlers
{
    public class MakePartGlobalCommandHandler
    {
        private readonly IPartRepository _partRepository;
        private readonly IDomainEventDispatcher _dispatcher;
        private readonly IAuthHelper _authHelper;

        public MakePartGlobalCommandHandler(
            IPartRepository partRepository,
            IDomainEventDispatcher dispatcher,
            IAuthHelper authHelper)
        {
            _partRepository = partRepository;
            _dispatcher = dispatcher;
            _authHelper = authHelper;
        }

        public OperationResult Handle(MakePartGlobalCommand command)
        {
            var result = new OperationResult();

            if (!_authHelper.CurrentAccountIsAdmin())
                return result.Failed("فقط ادمین سیستم می‌تواند قطعه را Global کند.");

            var part = _partRepository.Get(command.Id);
            if (part == null)
                return result.Failed("قطعه یافت نشد");

            if (part.IsGlobal)
                return result.Succeeded("قطعه از قبل Global است.");

            if (_partRepository.ExistsInScope(
                    part.PartNumber,
                    isGlobal: true,
                    ownerOrganizationId: null,
                    excludeId: part.Id))
            {
                return result.Failed("نسخه Global این Part Number از قبل وجود دارد.");
            }

            part.MakeGlobal(_authHelper.CurrentAccountId());

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return result.Succeeded("قطعه به حالت سراسری تغییر یافت");
        }
    }
}
