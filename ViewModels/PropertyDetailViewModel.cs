using RealEstate.Models;

namespace RealEstate.ViewModels
{
    public class PropertyDetailViewModel
    {
        // Thông tin bất động sản
        public Property Property { get; set; } = null!;

        // Danh sách hình ảnh
        public List<PropertyImage> Images { get; set; } = new();

        // Danh sách tiện ích
        public List<Amenity> Amenities { get; set; } = new();

        // Bất động sản liên quan
        public List<Property> RelatedProperties { get; set; } = new();

        // Ảnh chính
        public string MainImageUrl { get; set; } = "~/images/no-image.svg";
    }
}
