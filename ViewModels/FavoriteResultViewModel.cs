
namespace RealEstate.ViewModels
{
    public class FavoriteResultViewModel
    {
        public bool Success { get; set; }
        public bool IsFavorite { get; set; }
        public int FavoriteCount { get; set; }
        public int PropertyId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
