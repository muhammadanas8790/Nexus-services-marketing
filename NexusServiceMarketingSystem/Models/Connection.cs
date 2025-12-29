using System.ComponentModel.DataAnnotations;

namespace NexusServiceMarketingSystem.Models
{
    public enum ConnectionStatus
    {
        Active,
        TemporarilyInactive,
        PermanentlyInactive
    }

    public class Connection
    {
        public int Id { get; set; }

        [StringLength(16)]
        public string AccountId { get; set; } = string.Empty; // Custom: D + City(3) + Serial(12)

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public DateTime ActivationDate { get; set; } = DateTime.Now;
        public ConnectionStatus Status { get; set; } = ConnectionStatus.Active;
        
        public decimal DueAmount { get; set; }
    }
}
