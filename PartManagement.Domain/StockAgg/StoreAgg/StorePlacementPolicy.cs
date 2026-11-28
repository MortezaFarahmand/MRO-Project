using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Domain.StockAgg.StoreAgg
{
    public class StorePlacementPolicy
    {
        public long StoreId { get; private set; }
        

        private readonly List<PlacementCriterion> _criteria = new();
        public IReadOnlyCollection<PlacementCriterion> Criteria => _criteria.AsReadOnly();


        protected StorePlacementPolicy() { }

        public StorePlacementPolicy(long storeId)
        {
            StoreId = storeId;
            SeedDefaults();
        }

        private void SeedDefaults()
        {
            // اولویت پیش‌فرض: Hardها اول، Softها بعد
            _criteria.Add(new PlacementCriterion(CriterionType.HazardClass, CriterionEnforcement.Off, 1));
            _criteria.Add(new PlacementCriterion(CriterionType.EsdSensitive, CriterionEnforcement.Off, 2));
            _criteria.Add(new PlacementCriterion(CriterionType.ShelfLife, CriterionEnforcement.Off, 3));
            _criteria.Add(new PlacementCriterion(CriterionType.EnvironmentalClass, CriterionEnforcement.Off, 4));
            _criteria.Add(new PlacementCriterion(CriterionType.StockType, CriterionEnforcement.Off, 5));
            _criteria.Add(new PlacementCriterion(CriterionType.LocationKind, CriterionEnforcement.Off, 6));
            _criteria.Add(new PlacementCriterion(CriterionType.PartPhysical, CriterionEnforcement.Off, 7));
            _criteria.Add(new PlacementCriterion(CriterionType.AircraftModel, CriterionEnforcement.Off, 8));
            _criteria.Add(new PlacementCriterion(CriterionType.AtaChapter, CriterionEnforcement.Off, 9));
            _criteria.Add(new PlacementCriterion(CriterionType.KeywordGroup, CriterionEnforcement.Off, 10));
        }

        public void SetCriteria(IEnumerable<(CriterionType Type, CriterionEnforcement Enforcement, int Priority)> items)
        {
            foreach (var item in items)
            {
                var existing = _criteria.FirstOrDefault(c => c.Type == item.Type);
                if (existing != null)
                    existing.Update(item.Enforcement, item.Priority);
                else
                    _criteria.Add(new PlacementCriterion(item.Type, item.Enforcement, item.Priority));
            }
        }

        public IReadOnlyList<PlacementCriterion> GetActiveOrdered()
            => _criteria
                .Where(c => c.IsActive)
                .OrderBy(c => c.Priority)
                .ThenBy(c => c.Type)
                .ToList();

        public IReadOnlyList<PlacementCriterion> GetMandatoryOrdered()
            => _criteria
                .Where(c => c.IsMandatory)
                .OrderBy(c => c.Priority)
                .ToList();

        public bool HasAnyActive => _criteria.Any(c => c.IsActive);
        public bool HasMandatory => _criteria.Any(c => c.IsMandatory);

        public PlacementCriterion Get(CriterionType type)
            => _criteria.FirstOrDefault(c => c.Type == type);
    }
}