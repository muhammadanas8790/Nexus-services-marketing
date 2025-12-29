using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Data;
using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        // --- Employee Management ---
        public async Task<IActionResult> Employees()
        {
            var employees = await _userManager.GetUsersInRoleAsync("Employee");
            return View(employees);
        }

        [HttpGet]
        public IActionResult CreateEmployee()
        {
            ViewBag.RetailShops = new SelectList(_context.RetailShops, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(ApplicationUser model, string password)
        {
            if (ModelState.IsValid)
            {
                model.UserName = model.Email;
                var result = await _userManager.CreateAsync(model, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(model, "Employee");
                    return RedirectToAction(nameof(Employees));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            ViewBag.RetailShops = new SelectList(_context.RetailShops, "Id", "Name");
            return View(model);
        }

        // --- Retail Shop Management ---
        public async Task<IActionResult> RetailShops()
        {
            return View(await _context.RetailShops.ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateRetailShop()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRetailShop(RetailShop shop)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shop);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(RetailShops));
            }
            return View(shop);
        }

        // --- Vendor Management ---
        public async Task<IActionResult> Vendors()
        {
            return View(await _context.Vendors.ToListAsync());
        }
        
        [HttpGet]
        public IActionResult CreateVendor()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateVendor(Vendor vendor)
        {
             if (ModelState.IsValid)
            {
                _context.Add(vendor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Vendors));
            }
            return View(vendor);
        }

        // --- Plans Management ---
        public async Task<IActionResult> Plans()
        {
            return View(await _context.Plans.ToListAsync());
        }
    }
}
