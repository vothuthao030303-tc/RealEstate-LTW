using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Services;
namespace RealEstate.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin"), AutoValidateAntiforgeryToken]
public class ManagementController(ApplicationDbContext db,AdminManagementService service,ILogger<ManagementController> logger):Controller
{
 public async Task<IActionResult> Accounts(string? q,int page=1){page=Math.Clamp(page,1,100000);ViewBag.Q=q;ViewBag.Page=page;ViewBag.Roles=await db.Roles.AsNoTracking().ToListAsync();return View(await db.Accounts.AsNoTracking().Include(x=>x.Role).Where(x=>q==null||x.Username.Contains(q)||x.FullName.Contains(q)||x.Email.Contains(q)).OrderBy(x=>x.Id).Skip((page-1)*20).Take(20).ToListAsync());}
 [HttpPost] public Task<IActionResult> Account(int id,int roleId,bool active)=>Run("Accounts",()=>service.AccountAsync(id,int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,out var actor) ? actor : id,roleId,active));
 public async Task<IActionResult> Orders(string? q,int page=1){page=Math.Clamp(page,1,100000);ViewBag.Q=q;ViewBag.Page=page;return View(await db.Orders.AsNoTracking().Where(x=>q==null||x.OrderCode.Contains(q)||x.CustomerName.Contains(q)).OrderByDescending(x=>x.Id).Skip((page-1)*20).Take(20).ToListAsync());}
 public async Task<IActionResult> OrderDetail(int id){var o=await db.Orders.AsNoTracking().Include(x=>x.OrderDetails).FirstOrDefaultAsync(x=>x.Id==id);return o==null?NotFound():View(o);}
 [HttpPost] public Task<IActionResult> Order(int id,byte next,decimal deposit=0)=>Run("Orders",()=>service.OrderAsync(id,next,deposit));
 public async Task<IActionResult> Amenities()=>View(await db.Amenities.AsNoTracking().OrderBy(x=>x.Name).ToListAsync());
 [HttpPost] public Task<IActionResult> Amenity(int id,string name,string? icon,bool active)=>Run("Amenities",()=>service.AmenityAsync(id,name,icon,active));
 [HttpPost] public Task<IActionResult> DeleteAmenity(int id)=>Run("Amenities",()=>service.DeleteAmenityAsync(id));
 public async Task<IActionResult> Assign(int id){var p=await db.Properties.AsNoTracking().Include(x=>x.Amenities).FirstOrDefaultAsync(x=>x.Id==id);if(p==null)return NotFound();ViewBag.Amenities=await db.Amenities.AsNoTracking().ToListAsync();return View(p);}
 [HttpPost] public Task<IActionResult> AssignSave(int id,int[] amenities)=>Run("Assign",()=>service.AssignAsync(id,amenities),id);
 public async Task<IActionResult> Reports(){ViewBag.Accounts=await db.Accounts.CountAsync();ViewBag.Properties=await db.Properties.CountAsync();ViewBag.Completed=await db.Orders.CountAsync(x=>x.Status==3);ViewBag.Revenue=await db.Orders.Where(x=>x.Status==3 && x.PaymentStatus==2).SumAsync(x=>(decimal?)x.TotalAmount)??0;return View(await db.Orders.AsNoTracking().GroupBy(x=>x.Status).Select(g=>new RealEstate.ViewModels.Admin.OrderReportRow{Status=g.Key,Count=g.Count(),Total=g.Sum(x=>x.TotalAmount)}).ToListAsync());}
 private async Task<IActionResult> Run(string action,Func<Task<string?>> work,int? id=null){string? error="Dữ liệu không hợp lệ.";if(ModelState.IsValid){try{error=await work();}catch(Exception ex) when(ex is DbUpdateException or System.Data.Common.DbException){logger.LogError(ex,"Admin update failed");error="Không thể lưu dữ liệu. Vui lòng thử lại.";}}TempData[error==null?"Success":"Error"]=error??"Cập nhật thành công.";return RedirectToAction(action,new{id});}
}
