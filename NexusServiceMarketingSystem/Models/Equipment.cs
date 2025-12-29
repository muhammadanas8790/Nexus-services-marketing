namespace NexusServiceMarketingSystem.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Modem, Router
        public string ModelNumber { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public Vendor? Vendor { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
