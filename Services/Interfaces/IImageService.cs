
using Microsoft.AspNetCore.Http;

namespace RealEstate.Services.Interfaces
{
    public interface IImageService
    {
        // Ảnh danh mục
        Task<string> UploadCategoryImageAsync(IFormFile file);

        void DeleteCategoryImage(string? imagePath);

        // Ảnh đại diện bất động sản
        Task<string> UploadPropertyThumbnailAsync(IFormFile file);

        void DeletePropertyThumbnail(string? imagePath);

        // Album bất động sản
        Task<string> UploadPropertyGalleryImageAsync(IFormFile file);

        void DeletePropertyGalleryImage(string? imagePath);
    }
}
