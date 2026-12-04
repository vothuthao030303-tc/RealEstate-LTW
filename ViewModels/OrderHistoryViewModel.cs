
using RealEstate.Models;

namespace RealEstate.ViewModels
{
    public class OrderHistoryViewModel
    {
        public List<Order> Orders { get; set; } = new();

        public string? Keyword { get; set; }

        public int? Status { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 6;

        public int TotalCount { get; set; }

        public int TotalPages =>
            Math.Max(1,
                (int)Math.Ceiling(
                    (double)TotalCount / PageSize));

        public bool HasPrevious => Page > 1;

        public bool HasNext => Page < TotalPages;

        public bool IsEmpty => Orders.Count == 0;
    }
}
