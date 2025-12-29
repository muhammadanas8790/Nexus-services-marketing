namespace NexusServiceMarketingSystem.Models
{
    public class Bill
    {
        public int Id { get; set; }
        public int ConnectionId { get; set; }
        public Connection? Connection { get; set; }

        public DateTime BillDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        
        public decimal PlanAmount { get; set; }
        public decimal EquipmentCharges { get; set; }
        public decimal UsageCharges { get; set; } // For Call charges etc.
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; } // 12.24%
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
