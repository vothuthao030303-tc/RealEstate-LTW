using RealEstate.Models;
using RealEstate.ViewModels;

namespace RealEstate.Services.Interfaces
{
    public interface IPropertyService
    {
        Task<PropertyListViewModel> GetListAsync(PropertyFilterViewModel filter);
        Task<Property?> GetDetailAsync(int id);
        Task<PropertyDetailViewModel?> GetDetailViewModelAsync(int id);
        Task<bool> IncrementViewCountAsync(int id);
        Task<int?> GetViewCountAsync(int id);
        Task<List<Property>> GetFeaturedAsync(int count);
        Task<List<Property>> GetRelatedAsync(int id, int categoryId, int count);
    }
}
