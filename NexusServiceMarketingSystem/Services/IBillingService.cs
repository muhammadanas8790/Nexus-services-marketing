using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Services
{
    public interface IBillingService
    {
        Bill CalculateBill(Connection connection, Plan plan, decimal equipmentCost, decimal usageCharges, decimal previousDues);
    }
}
