
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;

namespace RealEstate.Controllers
{
    public class DatabaseTestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DatabaseTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (!HttpContext.RequestServices
                .GetRequiredService<IWebHostEnvironment>()
                .IsDevelopment())
            {
                return NotFound();
            }

            var connected = await _context.Database.CanConnectAsync();

            if (!connected)
            {
                return Content("Kết nối SQL Server thất bại!");
            }

            var result = new
            {
                Message = "Kết nối SQL Server thành công!",
                Database = _context.Database.GetDbConnection().Database,
                TotalCategories = await _context.Categories.CountAsync(),
                TotalProperties = await _context.Properties.CountAsync(),
                TotalAccounts = await _context.Accounts.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync()
            };
            return Json(result);
        }
    }
}
