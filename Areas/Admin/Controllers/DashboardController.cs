using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using Microsoft.AspNetCore.Authorization;

namespace RealEstate.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController(ApplicationDbContext db) : Controller
    {
        public async Task<IActionResult> Index()
        {
            ViewBag.Properties = await db.Properties.CountAsync();
            ViewBag.Accounts = await db.Accounts.CountAsync();
            ViewBag.Orders = await db.Orders.CountAsync();
            ViewBag.Revenue = await db.Orders.Where(o => o.Status == 3 && o.PaymentStatus == 2).SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            ViewBag.StatusCounts = await db.Orders.AsNoTracking().GroupBy(o => o.Status).Select(g => new RealEstate.ViewModels.Admin.OrderReportRow { Status = g.Key, Count = g.Count(), Total = g.Sum(o => o.TotalAmount) }).ToListAsync();
            return View();
        }
    }
}