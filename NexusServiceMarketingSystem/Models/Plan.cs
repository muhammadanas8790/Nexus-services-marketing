namespace NexusServiceMarketingSystem.Models
{
    public enum PlanType
    {
        DialUp,
        Broadband,
        Landline
    }

    public enum PlanDuration
    {
        Monthly,
        Quarterly,
        HalfYearly,
        Yearly
    }

    public class Plan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PlanType Type { get; set; }
        public PlanDuration Duration { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty; // Speed, Hours limits etc.
        public decimal Speed { get; set; } // In Kbps
        public int DataLimit { get; set; } // In MB, 0 for unlimited
        public decimal SecurityDeposit { get; set; }
    }
}
