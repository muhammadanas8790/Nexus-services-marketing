using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Services
{
    public interface IOrderService
    {
        Task<string> GenerateOrderIdAsync(PlanType planType);
    }
}
