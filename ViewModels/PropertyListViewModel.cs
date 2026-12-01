using RealEstate.Models;

namespace RealEstate.ViewModels
{
    public class PropertyListViewModel
    {
        public List<Property> Properties { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        public PropertyFilterViewModel Filter { get; set; } = new();

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalItems { get; set; }

        public int PageSize { get; set; }
    }
}
