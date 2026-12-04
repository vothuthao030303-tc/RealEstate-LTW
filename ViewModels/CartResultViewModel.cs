
namespace RealEstate.ViewModels
{
    public class CartResultViewModel
    {
        public bool Success { get; set; }

        public bool IsInCart { get; set; }

        public int PropertyId { get; set; }

        public int CartCount { get; set; }

        public int AvailableCount { get; set; }

        public int UnavailableCount { get; set; }

        public decimal TotalPrice { get; set; }

        public bool CanCheckout { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
    