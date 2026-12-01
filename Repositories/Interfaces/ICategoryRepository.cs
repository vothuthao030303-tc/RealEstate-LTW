using RealEstate.Models;

namespace RealEstate.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> GetActiveCategoriesAsync();
    }
}
