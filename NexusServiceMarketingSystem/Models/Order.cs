using System.ComponentModel.DataAnnotations;

namespace NexusServiceMarketingSystem.Models
{
    public enum OrderStatus
    {
        Pending,
        Feasible,
        NotFeasible,
        Approved,
        Connected,
        Rejected
    }

    public class Order
    {
        public int Id { get; set; }
        
        [StringLength(11)]
        public string OrderId { get; set; } = string.Empty; // Custom generated ID: D0000000001
        
        public int CustomerId { get; set; } // Initially null if guest? No, must create account first or capture details.
                                            // Requirements say customer applies. Let's assume User is created first.
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int PlanId { get; set; }
        public Plan? Plan { get; set; }
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public string InstallationAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

    }
}
