
using RealEstate.Models;

namespace RealEstate.ViewModels
{
    public class CartViewModel
    {
        public List<CartDetail> Items { get; set; } = new();

        public int TotalCount => Items.Count;

        public int AvailableCount => Items.Count(x =>
            x.Property.Status == 1
            && x.Property.Category.IsActive);

        public int UnavailableCount =>
            TotalCount - AvailableCount;

        public decimal TotalPrice => Items
            .Where(x =>
                x.Property.Status == 1
                && x.Property.Category.IsActive)
            .Sum(x => x.Property.Price);

        public bool IsEmpty => TotalCount == 0;

        public bool CanCheckout =>
            !IsEmpty && UnavailableCount == 0;
    }
}
