using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Domain.Stock.StoreAgg
{
    public class PlacementCriterion
    {
        public CriterionType Type { get; private set; }   // نام پراپرتی = Type
        public CriterionEnforcement Enforcement { get; private set; }

        /// <summary>
        /// عدد کوچکتر = اولویت بالاتر (1 اول ارزیابی می‌شود)
        /// </summary>
        public int Priority { get; private set; }



        protected PlacementCriterion() { }

        public PlacementCriterion(CriterionType type, CriterionEnforcement enforcement, int priority)
        {
            Type = type;
            Enforcement = enforcement;
            Priority = priority < 1 ? 1 : priority;
        }

        public void Update(CriterionEnforcement enforcement, int priority)
        {
            Enforcement = enforcement;
            Priority = priority < 1 ? 1 : priority;
        }

        public bool IsActive => Enforcement != CriterionEnforcement.Off;
        public bool IsMandatory => Enforcement == CriterionEnforcement.Mandatory;
    }
}
