using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Data;
using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateOrderIdAsync(PlanType planType)
        {
            // D for Dial-up, B for Broadband, T for Telephone (Landline)
            char typePrefix = planType switch
            {
                PlanType.DialUp => 'D',
                PlanType.Broadband => 'B',
                PlanType.Landline => 'T',
                _ => 'X'
            };

            // Get last order id to increment logic
            // Assuming simplified logic: Count + 1 padded to 10 digits
            // Realistically we should look for the last ID of this type
            var lastOrder = await _context.Orders
                .Where(o => o.OrderId.StartsWith(typePrefix.ToString()))
                .OrderByDescending(o => o.Id) // Id is int
                .FirstOrDefaultAsync();

            long nextSerial = 1;
            if (lastOrder != null)
            {
                // Extract numeric part. Format D0000000001
                string numericPart = lastOrder.OrderId.Substring(1);
                 if (long.TryParse(numericPart, out long lastSerial))
                 {
                     nextSerial = lastSerial + 1;
                 }
            }

            return $"{typePrefix}{nextSerial.ToString("D10")}";
        }
    }
}
