using RealEstate.Models;

namespace RealEstate.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetActiveCategoriesAsync();

        void ClearCache();
    }
}
