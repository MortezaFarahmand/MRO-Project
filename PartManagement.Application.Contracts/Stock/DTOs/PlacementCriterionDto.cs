using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Contracts.Stock.DTOs
{
    public class PlacementCriterionDto
    {
        public CriterionType Type { get; set; }
        public CriterionEnforcement Enforcement { get; set; }
        public int Priority { get; set; }
    }
}
