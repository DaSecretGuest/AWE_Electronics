namespace AWE.BLL.BusinessRules
{
    // Placeholder for future business rules (coupon rules, loyalty, etc.)
    public abstract class BusinessRuleBase
    {
        public abstract bool IsValid();
        public abstract string Message { get; }
    }
}
