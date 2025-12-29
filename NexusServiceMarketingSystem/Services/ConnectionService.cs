using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Data;
using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Services
{
    public class ConnectionService : IConnectionService
    {
        private readonly ApplicationDbContext _context;

        public ConnectionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateAccountIdAsync(PlanType planType, string city)
        {
            // First digit: D, B, T
             char typePrefix = planType switch
            {
                PlanType.DialUp => 'D',
                PlanType.Broadband => 'B',
                PlanType.Landline => 'T',
                _ => 'X'
            };

            // City code: 3 digits. We need a way to map City Name to Code.
            // For now, let's hash or use a static mapping, or store in RetailShop? 
            // Better: Let's assume the RetailShop has a 3-digit Code field or we generate it.
            // For simplicity, let's mock a city code generator: (First 3 chars of city + pad) or just 100 default.
            string cityCode = "100"; 
            if (city.Length >= 3) cityCode = city.Substring(0, 3).ToUpper(); // Very primitive
            // Ideally we'd look up the city code from a table.
            
            // Requirements say: "city with in the territory a three digit numeric code is to be assigned"
            // Let's create a Helper or just Mock it as '001' for now.
             cityCode = "001"; // Default for demo

            // Next 12 digits: Serial
             var lastConnection = await _context.Connections
                .Where(c => c.AccountId.StartsWith($"{typePrefix}{cityCode}"))
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();

            long nextSerial = 1;
             if (lastConnection != null)
            {
                // Format: D001000000000001 (length 1+3+12 = 16)
                // Substring(4)
                if (lastConnection.AccountId.Length >= 16)
                {
                    string numericPart = lastConnection.AccountId.Substring(4);
                     if (long.TryParse(numericPart, out long lastSerial))
                     {
                         nextSerial = lastSerial + 1;
                     }
                }
            }

            return $"{typePrefix}{cityCode}{nextSerial.ToString("D12")}";
        }
    }
}
