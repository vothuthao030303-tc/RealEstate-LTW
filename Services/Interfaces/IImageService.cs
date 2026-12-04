using Microsoft.AspNetCore.Http;

namespace RealEstate.Services.Interfaces
{
    public interface IImageService
    {
        Task<string> UploadCategoryImageAsync(IFormFile file);

        void DeleteCategoryImage(string? imagePath);
    }
}