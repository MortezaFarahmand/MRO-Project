using PartManagement.Application.Contracts.Stock.DTOs;

namespace PartManagement.Application.Contracts.Stock.Commands
{
    public class UpdateStorePlacementPolicyCommand
    {
        public long StoreId { get; set; }
        public List<PlacementCriterionDto> Criteria { get; set; } = new();
    }
}
