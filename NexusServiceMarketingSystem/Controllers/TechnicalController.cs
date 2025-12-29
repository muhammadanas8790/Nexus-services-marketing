using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Data;
using NexusServiceMarketingSystem.Models;
using NexusServiceMarketingSystem.Services;

namespace NexusServiceMarketingSystem.Controllers
{
    [Authorize(Roles = "Technical")]
    public class TechnicalController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConnectionService _connectionService;

        public TechnicalController(ApplicationDbContext context, IConnectionService connectionService)
        {
            _context = context;
            _connectionService = connectionService;
        }

        public async Task<IActionResult> Index()
        {
            // Dashboard: Show Pending Orders and Active Connections count
            ViewBag.PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
            ViewBag.FeasibleOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Feasible);
            return View();
        }

        // List orders needing feasibility check
        public async Task<IActionResult> FeasibilityCheck()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Plan)
                .Where(o => o.Status == OrderStatus.Pending)
                .ToListAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFeasibility(int id, bool isFeasible)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = isFeasible ? OrderStatus.Feasible : OrderStatus.NotFeasible;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(FeasibilityCheck));
        }

        // List orders ready for installation (Feasible)
        public async Task<IActionResult> PendingInstallations()
        {
             var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Plan)
                .Where(o => o.Status == OrderStatus.Feasible)
                .ToListAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> InstallConnection(int orderId)
        {
            var order = await _context.Orders.Include(o => o.Plan).FirstOrDefaultAsync(o => o.Id == orderId);
            if (order != null && order.Status == OrderStatus.Feasible)
            {
                // Create Connection with generated Account ID
                var accountId = await _connectionService.GenerateAccountIdAsync(order.Plan.Type, order.City);
                
                var connection = new Connection
                {
                    OrderId = order.Id,
                    UserId = order.UserId,
                    AccountId = accountId,
                    ActivationDate = DateTime.Now,
                    Status = ConnectionStatus.Active,
                    DueAmount = 0
                };
                
                _context.Connections.Add(connection);
                
                // Update Order Status
                order.Status = OrderStatus.Connected;
                
                await _context.SaveChangesAsync();
                
                // Maybe redirect to details?
            }
            return RedirectToAction(nameof(PendingInstallations));
        }

        public async Task<IActionResult> Connections()
        {
            var connections = await _context.Connections
                .Include(o => o.Order)
                .Include(u => u.User)
                .ToListAsync();
            return View(connections);
        }
    }
}
