using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Data;
using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Services
{
    public class BillingService : IBillingService
    {
        private readonly ApplicationDbContext _context;

        public BillingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Bill CalculateBill(Connection connection, Plan plan, decimal equipmentCost, decimal usageCharges, decimal previousDues)
        {
            // Calculate Corporate Discount
            // Logic: 10-15 (25%), 15-25 (50%), 25-50 (75%), >50 (100%)
            // We need to count ACTIVE connections for this user.
            
            // Note: Since this is a synchronous method in the interface, we strictly should use async/await but the interface was defined synchronous.
            // For simplicity in this fix, we will use .Result or modify interface. 
            // Better: use sync query since we are in a logic service, or just .Count().
            
            int connectionCount = _context.Connections.Count(c => c.UserId == connection.UserId && c.Status == ConnectionStatus.Active);
            
            // Adjust count to include the current one if not yet active/saved (edge case), but usually bill is for active.
            // Requirement says "if connections are taken".
            
            decimal discountPercent = 0;
            if (connectionCount >= 10 && connectionCount < 15) discountPercent = 0.25m;
            else if (connectionCount >= 15 && connectionCount < 25) discountPercent = 0.50m;
            else if (connectionCount >= 25 && connectionCount <= 50) discountPercent = 0.75m;
            else if (connectionCount > 50) discountPercent = 1.00m;

            decimal discountAmount = plan.Price * discountPercent;

            var bill = new Bill
            {
                ConnectionId = connection.Id,
                BillDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(15),
                PlanAmount = plan.Price,
                EquipmentCharges = equipmentCost,
                UsageCharges = usageCharges,
                Discount = discountAmount
            };

            decimal subTotal = bill.PlanAmount + bill.EquipmentCharges + bill.UsageCharges - bill.Discount + previousDues;
            
            // Tax 12.24% on the billed amount
            bill.TaxAmount = subTotal * 0.1224m;
            
            bill.TotalAmount = subTotal + bill.TaxAmount;
            
            return bill;
        }
    }
}
