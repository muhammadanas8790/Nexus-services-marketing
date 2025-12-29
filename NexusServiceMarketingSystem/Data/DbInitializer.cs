using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            context.Database.EnsureCreated();

            // Seed Roles
            string[] usageRoles = { "Admin", "Employee", "Technical", "Account", "Customer" };
            foreach (var roleName in usageRoles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin
             var adminEmail = "admin@nexus.com";
             if (await userManager.FindByEmailAsync(adminEmail) == null)
             {
                 var adminUser = new ApplicationUser
                 {
                     UserName = adminEmail,
                     Email = adminEmail,
                     FullName = "Nexus Admin",
                     Address = "HQ",
                     EmailConfirmed = true
                 };
                 var result = await userManager.CreateAsync(adminUser, "Admin@123");
                 if (result.Succeeded)
                 {
                     await userManager.AddToRoleAsync(adminUser, "Admin");
                 }
             }

             // Seed Plans
             if (!context.Plans.Any())
             {
                 var plans = new List<Plan>
                 {
                     // Dial-Up
                     new Plan { Name = "Dial-Up 10 Hrs", Type = PlanType.DialUp, Duration = PlanDuration.Monthly, Price = 50, Description = "10 Hours Validity", SecurityDeposit = 325 },
                     new Plan { Name = "Dial-Up 30 Hrs", Type = PlanType.DialUp, Duration = PlanDuration.Quarterly, Price = 130, Description = "30 Hours Validity", SecurityDeposit = 325 },
                     new Plan { Name = "Dial-Up 60 Hrs", Type = PlanType.DialUp, Duration = PlanDuration.HalfYearly, Price = 260, Description = "60 Hours Validity", SecurityDeposit = 325 },
                     new Plan { Name = "Dial-Up Unlimited Monthly", Type = PlanType.DialUp, Duration = PlanDuration.Monthly, Price = 75, Description = "Unlimited 28Kbps", Speed = 28, SecurityDeposit = 325 },
                     new Plan { Name = "Dial-Up Unlimited 56kbps", Type = PlanType.DialUp, Duration = PlanDuration.Monthly, Price = 100, Description = "Unlimited 56Kbps", Speed = 56, SecurityDeposit = 325 },

                     // Broadband
                     new Plan { Name = "Broadband 30 Hrs", Type = PlanType.Broadband, Duration = PlanDuration.Monthly, Price = 175, Description = "30 Hours Usage", SecurityDeposit = 500 },
                     new Plan { Name = "Broadband Unlimited 64kbps", Type = PlanType.Broadband, Duration = PlanDuration.Monthly, Price = 225, Description = "Unlimited 64Kbps", Speed = 64, SecurityDeposit = 500 },

                     // Landline
                     new Plan { Name = "Landline Unlimited Local", Type = PlanType.Landline, Duration = PlanDuration.Yearly, Price = 75, Description = "Unlimited Rental - Call charges 55c/min", SecurityDeposit = 250 },
                     new Plan { Name = "Landline Monthly", Type = PlanType.Landline, Duration = PlanDuration.Monthly, Price = 35, Description = "Monthly Rental - Call charges 75c/min", SecurityDeposit = 250 },
                 };
                 context.Plans.AddRange(plans);
                 await context.SaveChangesAsync();
             }
        }
    }
}
