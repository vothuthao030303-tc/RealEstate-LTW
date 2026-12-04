
using RealEstate.Models;

namespace RealEstate.ViewModels
{
    public class FavoriteViewModel
    {
        public List<Property> Properties { get; set; } = new();
        public int TotalCount => Properties.Count;
        public bool IsEmpty => TotalCount == 0;
    }
}
