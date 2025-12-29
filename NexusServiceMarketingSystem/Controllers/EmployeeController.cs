using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Data;
using NexusServiceMarketingSystem.Models;
using NexusServiceMarketingSystem.Services;

namespace NexusServiceMarketingSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderService _orderService;

        public EmployeeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IOrderService orderService)
        {
            _context = context;
            _userManager = userManager;
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrder()
        {
            ViewBag.Plans = new SelectList(_context.Plans, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order, string customerName, string customerEmail, string customerPhone, string customerAddress)
        {
            // Simplified: Employee creates order for a NEW customer on the spot.
            // Ideally should check if user exists.
            
            var user = await _userManager.FindByEmailAsync(customerEmail);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    FullName = customerName,
                    PhoneNumber = customerPhone,
                    Address = customerAddress,
                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(user, "Customer@123"); // Default password
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Customer");
                }
                else
                {
                    foreach(var err in result.Errors) ModelState.AddModelError("", err.Description);
                    ViewBag.Plans = new SelectList(_context.Plans, "Id", "Name");
                    return View(order);
                }
            }

            var plan = await _context.Plans.FindAsync(order.PlanId);
            order.UserId = user.Id;
            order.Status = OrderStatus.Pending;
            order.OrderId = await _orderService.GenerateOrderIdAsync(plan.Type);
            
            _context.Add(order);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Orders));
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Plan)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }
    }
}
