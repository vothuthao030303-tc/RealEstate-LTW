using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;

namespace RealEstate.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin"), ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Properties = await db.Properties.CountAsync();
        ViewBag.Available = await db.Properties.CountAsync(x=>x.Status==1);
        ViewBag.Accounts = await db.Accounts.CountAsync();
        ViewBag.Pending = await db.Orders.CountAsync(x=>x.Status==0);
        ViewBag.Revenue = await db.Orders.Where(x=>x.Status==3).SumAsync(x=>(decimal?)x.TotalAmount) ?? 0;
        ViewBag.StatusCounts = await db.Orders.GroupBy(x=>x.Status).Select(g=>new KeyValuePair<byte,int>(g.Key,g.Count())).ToListAsync();
        return View(await db.Orders.AsNoTracking().OrderByDescending(x=>x.Id).Take(10).ToListAsync());
    }
}
