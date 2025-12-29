using Microsoft.AspNetCore.Identity;

namespace NexusServiceMarketingSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public int? RetailShopId { get; set; } // If employee belongs to a shop
        public RetailShop? RetailShop { get; set; }
    }
}
