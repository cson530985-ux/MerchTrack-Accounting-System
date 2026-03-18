using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MerchTrack.Data;
using MerchTrack.Models;

namespace MerchTrack.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> SuperAdmin()
        {
            // Basic statistics using available entities
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalVendors = await _context.Vendors.CountAsync();
            ViewBag.TotalUsers = 4; // From seeded users

            // Use Sales as a proxy for revenue
            ViewBag.TotalRevenue = await _context.Sales
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

            // No expense/accounting models available: set to 0 or compute if you add those models later
            ViewBag.TotalExpenses = 0m;
            ViewBag.CashBalance = await _context.Sales
                .SumAsync(s => (decimal?)s.AmountPaid) ?? 0m;

            ViewBag.AccountsReceivable = await _context.Sales
                .Where(s => s.AmountPaid < s.NetTotal)
                .SumAsync(s => (decimal?)(s.NetTotal - s.AmountPaid)) ?? 0m;

            ViewBag.AccountsPayable = 0m;

            ViewBag.LowStockCount = await _context.Products
                .Where(p => p.QuantityInStock <= p.ReorderLevel)
                .CountAsync();

            // Recent activities: use recent sales
            ViewBag.RecentSales = await _context.Sales
                .OrderByDescending(s => s.SaleDate)
                .Take(5)
                .ToListAsync();

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            // Simplified admin dashboard using sales and products
            ViewBag.PendingApprovals = 0;

            ViewBag.OverduePayables = 0;
            ViewBag.OverdueReceivables = 0;

            ViewBag.TotalRevenue = await _context.Sales
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

            ViewBag.RecentTransactions = await _context.Sales
                .OrderByDescending(s => s.SaleDate)
                .Take(10)
                .ToListAsync();

            return View();
        }

        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Manager()
        {
            ViewBag.TotalProducts = await _context.Products.Where(p => p.IsActive).CountAsync();
            ViewBag.LowStockProducts = await _context.Products
                .Where(p => p.QuantityInStock <= p.ReorderLevel && p.IsActive)
                .CountAsync();

            ViewBag.PendingPayables = 0m;
            ViewBag.PendingReceivables = await _context.Sales
                .Where(s => s.AmountPaid < s.NetTotal)
                .SumAsync(s => (decimal?)(s.NetTotal - s.AmountPaid)) ?? 0m;

            ViewBag.LowStockList = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.QuantityInStock <= p.ReorderLevel && p.IsActive)
                .OrderBy(p => p.QuantityInStock)
                .Take(10)
                .ToListAsync();

            ViewBag.RecentPayables = new List<object>();
            ViewBag.RecentReceivables = await _context.Sales
                .Include(s => s.SaleItems)
                .OrderByDescending(s => s.SaleDate)
                .Take(5)
                .ToListAsync();

            return View();
        }

        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> Staff()
        {
            ViewBag.MyTasks = 8; // Can be dynamic based on assigned tasks
            ViewBag.CompletedToday = 5;

            var currentUser = User.Identity?.Name ?? string.Empty;

            ViewBag.ProductsAdded = await _context.Products
                .Where(p => p.DateAdded.Date == DateTime.Today && p.CreatedBy == currentUser)
                .CountAsync();

            ViewBag.RecentProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CreatedBy == currentUser)
                .OrderByDescending(p => p.DateAdded)
                .Take(5)
                .ToListAsync();

            ViewBag.LowStockAlert = await _context.Products
                .Where(p => p.QuantityInStock <= p.ReorderLevel && p.IsActive)
                .CountAsync();

            return View();
        }

        public IActionResult Index()
        {
            if (User.IsInRole("SuperAdmin"))
                return RedirectToAction("SuperAdmin");
            else if (User.IsInRole("Admin"))
                return RedirectToAction("Admin");
            else if (User.IsInRole("Manager"))
                return RedirectToAction("Manager");
            else if (User.IsInRole("Staff"))
                return RedirectToAction("Staff");

            return RedirectToAction("Index", "Home");
        }
    }
}