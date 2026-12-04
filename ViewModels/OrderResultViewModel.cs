
namespace RealEstate.ViewModels
{
    public class OrderResultViewModel
    {
        public bool Success { get; set; }

        public int OrderId { get; set; }

        public string OrderCode { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}
