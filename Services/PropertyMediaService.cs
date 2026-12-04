using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Services.Interfaces;
namespace RealEstate.Services;
public class PropertyMediaService(ApplicationDbContext db, IImageService images, ILogger<PropertyMediaService> logger)
{
    public Task<Property?> GetAsync(int id) => db.Properties.AsNoTracking().Include(p=>p.PropertyImages.OrderBy(i=>i.SortOrder).ThenBy(i=>i.Id)).FirstOrDefaultAsync(p=>p.Id==id);
    public async Task<string?> AddAsync(int id, List<IFormFile> files)
    {
        if(files.Count==0 || files.Count>10) return "Chọn từ 1 đến 10 ảnh.";
        var paths=new List<string>();
        try {
            await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var p=await db.Properties.Include(p=>p.PropertyImages).FirstOrDefaultAsync(p=>p.Id==id);
            if(p==null || p.PropertyImages.Count+files.Count>10) return "Không tồn tại hoặc vượt giới hạn 10 ảnh.";
            int sort=p.PropertyImages.Select(i=>i.SortOrder).DefaultIfEmpty(0).Max();
            foreach(var file in files){var path=await images.UploadPropertyGalleryImageAsync(file); paths.Add(path); p.PropertyImages.Add(new PropertyImage{ImageUrl=path,SortOrder=++sort});}
            await db.SaveChangesAsync(); await tx.CommitAsync(); return null;
        } catch(ArgumentException ex){foreach(var path in paths) Cleanup(path); return ex.Message;}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or DbUpdateException or System.Data.Common.DbException){logger.LogError(ex,"Album {Id}",id);return "Không thể lưu album. Kiểm tra dữ liệu và quyền ghi.";}
    }
    public async Task<string?> DeleteAsync(int id,int imageId){var image=await db.PropertyImages.FirstOrDefaultAsync(i=>i.Id==imageId && i.PropertyId==id);if(image==null)return "Không tìm thấy ảnh.";db.Remove(image);await db.SaveChangesAsync();Cleanup(image.ImageUrl);return null;}
    public async Task<string?> SortAsync(int id,int imageId,int sortOrder){if(sortOrder<0 || sortOrder>10000)return "Thứ tự không hợp lệ.";var image=await db.PropertyImages.FirstOrDefaultAsync(i=>i.Id==imageId && i.PropertyId==id);if(image==null)return "Không tìm thấy ảnh.";image.SortOrder=sortOrder;await db.SaveChangesAsync();return null;}
    private void Cleanup(string path){try{images.DeletePropertyGalleryImage(path);}catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){logger.LogWarning(ex,"Không thể xóa ảnh {Path}",path);}}
}
