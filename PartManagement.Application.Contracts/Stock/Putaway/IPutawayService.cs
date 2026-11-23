
using PartManagement.Application.Contracts.Stock.DTOs;

namespace PartManagement.Application.Contracts.Stock.Putaway
{
    public interface IPutawayService
    {
        PutawayResultDto Suggest(PutawayRequestDto request);
    }
}
