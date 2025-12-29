using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Services
{
    public interface IConnectionService
    {
        Task<string> GenerateAccountIdAsync(PlanType planType, string city);
    }
}
