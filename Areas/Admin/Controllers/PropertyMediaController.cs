using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Services;
namespace RealEstate.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin"), AutoValidateAntiforgeryToken]
public class PropertyMediaController(PropertyMediaService service) : Controller
{
    public async Task<IActionResult> Index(int id){var p=await service.GetAsync(id);return p==null?NotFound():View(p);}
    [HttpPost, RequestSizeLimit(23068672)] public async Task<IActionResult> Add(int id,List<IFormFile> files)=>Finish(id,ModelState.IsValid ? await service.AddAsync(id,files) : "Dữ liệu không hợp lệ.");
    [HttpPost] public async Task<IActionResult> Delete(int id,int imageId)=>Finish(id,ModelState.IsValid ? await service.DeleteAsync(id,imageId) : "Dữ liệu không hợp lệ.");
    [HttpPost] public async Task<IActionResult> Sort(int id,int imageId,int sortOrder)=>Finish(id,ModelState.IsValid ? await service.SortAsync(id,imageId,sortOrder) : "Dữ liệu không hợp lệ.");
    private IActionResult Finish(int id,string? error){TempData[error==null?"Success":"Error"]=error??"Đã cập nhật album.";return RedirectToAction(nameof(Index),new{id});}
}
