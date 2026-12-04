using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Helpers;
using System.Data;
using System.Security.Claims;
using System.Globalization;
using System.Text;

namespace RealEstate.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin"), AutoValidateAntiforgeryToken, ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public class ManageController(ApplicationDbContext db, ILogger<ManageController> logger) : Controller
{
    private IActionResult Back(string kind, string message, bool ok=true) { TempData[ok?"Success":"Error"]=message; return RedirectToAction(nameof(Index),new {kind}); }
    private static bool Text(string? s,int max)=>!string.IsNullOrWhiteSpace(s)&&s.Length<=max;
    private static string Slug()=>Guid.NewGuid().ToString("N");
    [HttpGet]
    public async Task<IActionResult> Index(string kind="properties", string? q=null,int page=1)
    {
        q=(q??"").Trim(); if(q.Length>100 || page<1 || page>100000) return BadRequest();
        ViewBag.Kind=kind; ViewBag.Q=q; ViewBag.Page=page;
        int skip=(page-1)*20;
        switch(kind)
        {
            case "categories": return View(await db.Categories.AsNoTracking().Where(x=>x.Name.Contains(q)).OrderBy(x=>x.Id).Skip(skip).Take(21).ToListAsync());
            case "amenities": return View(await db.Amenities.AsNoTracking().Where(x=>x.Name.Contains(q)).OrderBy(x=>x.Id).Skip(skip).Take(21).ToListAsync());
            case "properties": return View(await db.Properties.AsNoTracking().Include(x=>x.Category).Where(x=>x.Name.Contains(q)||x.Address.Contains(q)).OrderByDescending(x=>x.Id).Skip(skip).Take(21).ToListAsync());
            case "orders": return View(await db.Orders.AsNoTracking().Where(x=>x.OrderCode.Contains(q)||x.CustomerName.Contains(q)).OrderByDescending(x=>x.Id).Skip(skip).Take(21).ToListAsync());
            case "accounts": return View(await db.Accounts.AsNoTracking().Include(x=>x.Role).Where(x=>x.Username.Contains(q)||x.FullName.Contains(q)).OrderByDescending(x=>x.Id).Skip(skip).Take(21).ToListAsync());
            default:return NotFound();
        }
    }
    [HttpGet]
    public async Task<IActionResult> Edit(string kind,int id=0)
    {
        ViewBag.Kind=kind;
        switch(kind)
        {
            case "categories": return View(id==0?new Category{IsActive=true}:await db.Categories.FindAsync(id));
            case "amenities": return View(id==0?new Amenity{IsActive=true}:await db.Amenities.FindAsync(id));
            case "properties":
                ViewBag.Categories=await db.Categories.AsNoTracking().OrderBy(x=>x.Name).ToListAsync();
                ViewBag.Amenities=await db.Amenities.AsNoTracking().OrderBy(x=>x.Name).ToListAsync();
                return View(id==0?new Property{Status=1}:await db.Properties.Include(x=>x.Amenities).Include(x=>x.PropertyImages).FirstOrDefaultAsync(x=>x.Id==id));
            case "orders": return View(await db.Orders.AsNoTracking().Include(x=>x.OrderDetails).FirstOrDefaultAsync(x=>x.Id==id));
            default:return NotFound();
        }
    }
    [HttpPost]
    public async Task<IActionResult> SaveCategory(int id,string name,string? description,bool active)
    {
        if(!ModelState.IsValid||!Text(name,100)||description?.Length>500) return Back("categories","Dữ liệu không hợp lệ",false);
        var x=id==0?new Category{Slug=Slug()}:await db.Categories.FindAsync(id); if(x==null)return NotFound();
        x.Name=name.Trim();x.Description=description;x.IsActive=active;if(id==0)db.Categories.Add(x);return await Save("categories");
    }
    [HttpPost]
    public async Task<IActionResult> SaveAmenity(int id,string name,bool active)
    {
        if(!ModelState.IsValid||!Text(name,100))return Back("amenities","Dữ liệu không hợp lệ",false);
        var x=id==0?new Amenity():await db.Amenities.FindAsync(id);if(x==null)return NotFound();x.Name=name.Trim();x.IsActive=active;if(id==0)db.Amenities.Add(x);return await Save("amenities");
    }
    [HttpPost]
    public async Task<IActionResult> SaveProperty(int id,int categoryId,string name,decimal price,decimal area,string address,string province,string? description,string? thumbnail,int bedrooms,int bathrooms,int floors,byte status,bool featured,int[]? amenityIds)
    {
        if(!ModelState.IsValid||!Text(name,200)||!Text(address,255)||!Text(province,100)||price<=0||price>9999999999999999m||area<=0||area>99999999m||bedrooms<0||bathrooms<0||floors<0||status>1||(!string.IsNullOrWhiteSpace(thumbnail)&&(!ImageUrlHelper.IsValid(thumbnail)||thumbnail.Length>250)))return Back("properties","Dữ liệu không hợp lệ",false);
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var x=id==0?new Property{Slug=Slug(),CreatedAt=DateTime.Now}:await db.Properties.Include(p=>p.Amenities).FirstOrDefaultAsync(p=>p.Id==id);
        if(x==null)return NotFound();if(!await db.Categories.AnyAsync(c=>c.Id==categoryId))return Back("properties","Danh mục không tồn tại",false);
        if(id!=0&&x.Status>=2)return Back("properties","BĐS đang giao dịch hoặc đã bán không thể sửa tại đây",false);
        x.CategoryId=categoryId;x.Name=name.Trim();x.Price=price;x.Area=area;x.Address=address.Trim();x.Province=province.Trim();x.Description=description;x.Thumbnail=string.IsNullOrWhiteSpace(thumbnail)?null:ImageUrlHelper.Normalize(thumbnail);x.Bedrooms=bedrooms;x.Bathrooms=bathrooms;x.Floors=floors;x.Status=status;x.IsFeatured=featured;x.UpdatedAt=DateTime.Now;
        x.Amenities.Clear();foreach(var a in await db.Amenities.Where(a=>(amenityIds ?? Array.Empty<int>()).Contains(a.Id)).ToListAsync())x.Amenities.Add(a);
        if(id==0)db.Properties.Add(x);try{await db.SaveChangesAsync();await tx.CommitAsync();return Back("properties","Đã lưu bất động sản");}catch(Exception e){logger.LogError(e,"Save property");return Back("properties","Không thể lưu",false);}
    }
    [HttpPost]
    public async Task<IActionResult> AddImage(int id,string url,string? alt,int sortOrder)
    {
        if(!ModelState.IsValid||!Text(url,250)||!ImageUrlHelper.IsValid(url)||alt?.Length>200||sortOrder<0||!await db.Properties.AnyAsync(x=>x.Id==id))return Back("properties","Ảnh không hợp lệ",false);
        db.PropertyImages.Add(new PropertyImage{PropertyId=id,ImageUrl=ImageUrlHelper.Normalize(url),AltText=alt,SortOrder=sortOrder});return await Save("properties");
    }
    [HttpPost]
    public async Task<IActionResult> RemoveImage(int id){await db.PropertyImages.Where(x=>x.Id==id).ExecuteDeleteAsync();return Back("properties","Đã xử lý ảnh");}
    [HttpPost]
    public async Task<IActionResult> ToggleAccount(int id)
    {
        var x=await db.Accounts.Include(a=>a.Role).FirstOrDefaultAsync(a=>a.Id==id);if(x==null)return NotFound();if(x.Role.Name=="Admin"||User.FindFirstValue(ClaimTypes.NameIdentifier)==id.ToString())return Back("accounts","Không thể khóa quản trị viên",false);x.IsActive=!x.IsActive;return await Save("accounts");
    }
    [HttpPost]
    public async Task<IActionResult> Transition(int id,byte target,decimal deposit=0)
    {
        if(!ModelState.IsValid)return BadRequest();await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try{
            var o=await db.Orders.Include(x=>x.OrderDetails).FirstOrDefaultAsync(x=>x.Id==id);if(o==null)return NotFound();
            bool valid=(o.Status==0&&target==1)||(o.Status==1&&target==2&&deposit>0&&deposit<=o.TotalAmount)||(o.Status==2&&target==3)||(o.Status<=1&&target==4&&o.PaymentStatus==0&&o.DepositAmount==0);
            if(!valid||o.OrderDetails.Count==0)return Back("orders","Chuyển trạng thái không hợp lệ",false);
            foreach(var pid in o.OrderDetails.Select(x=>x.PropertyId).Distinct().OrderBy(x=>x)){
                var p=await db.Properties.FindAsync(pid);if(p==null||p.Status!=2||await db.OrderDetails.AnyAsync(d=>d.PropertyId==pid&&d.OrderId!=id&&d.Order.Status!=4))return Back("orders","Trạng thái bất động sản không nhất quán",false);
                if(target==3||target==4){p.Status=(byte)(target==3?3:1);p.UpdatedAt=DateTime.Now;}
            }
            o.Status=target;o.UpdatedAt=DateTime.Now;if(target==2){o.DepositAmount=deposit;o.PaymentStatus=1;}if(target==3)o.PaymentStatus=2;
            await db.SaveChangesAsync();await tx.CommitAsync();return Back("orders","Đã cập nhật giao dịch");
        }catch(Exception e){logger.LogError(e,"Order transition");return Back("orders","Không thể cập nhật giao dịch",false);}
    }
    private async Task<IActionResult> Save(string kind){try{await db.SaveChangesAsync();return Back(kind,"Đã lưu thay đổi");}catch(DbUpdateException e){logger.LogError(e,"Admin save");return Back(kind,"Không thể lưu dữ liệu",false);}}
    [HttpGet]
    public async Task<IActionResult> Export(){var rows=await db.Orders.AsNoTracking().OrderByDescending(x=>x.Id).ToListAsync();var csv=new StringBuilder("OrderId,CreatedAt,Status,TotalAmount,DepositAmount\r\n");foreach(var x in rows)csv.AppendLine(FormattableString.Invariant($"{x.Id},{x.CreatedAt:yyyy-MM-dd},{x.Status},{x.TotalAmount},{x.DepositAmount}"));return File(Encoding.UTF8.GetBytes(csv.ToString()),"text/csv","orders.csv");}
}
