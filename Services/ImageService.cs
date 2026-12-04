
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using RealEstate.Services.Interfaces;

namespace RealEstate.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 2 * 1024 * 1024;

        private const string CategoryPath =
            "/uploads/categories/";

        private const string PropertyThumbnailPath =
            "/uploads/properties/thumbnails/";

        private const string PropertyGalleryPath =
            "/uploads/properties/gallery/";

        private static readonly string[] AllowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // ========================================
        // 1. ẢNH DANH MỤC
        // ========================================

        public Task<string> UploadCategoryImageAsync(
            IFormFile file)
        {
            return UploadImageAsync(file, CategoryPath);
        }

        public void DeleteCategoryImage(string? imagePath)
        {
            DeleteImage(imagePath, CategoryPath);
        }

        // ========================================
        // 2. ẢNH ĐẠI DIỆN BẤT ĐỘNG SẢN
        // ========================================

        public Task<string> UploadPropertyThumbnailAsync(
            IFormFile file)
        {
            return UploadImageAsync(
                file, PropertyThumbnailPath);
        }

        public void DeletePropertyThumbnail(
            string? imagePath)
        {
            DeleteImage(
                imagePath, PropertyThumbnailPath);
        }

        // ========================================
        // 3. ALBUM BẤT ĐỘNG SẢN
        // ========================================

        public Task<string> UploadPropertyGalleryImageAsync(
            IFormFile file)
        {
            return UploadImageAsync(
                file, PropertyGalleryPath);
        }

        public void DeletePropertyGalleryImage(
            string? imagePath)
        {
            DeleteImage(
                imagePath, PropertyGalleryPath);
        }

        // ========================================
        // 4. UPLOAD ẢNH DÙNG CHUNG
        // ========================================

        private async Task<string> UploadImageAsync(
            IFormFile file,
            string uploadPath)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException(
                    "Vui lòng chọn hình ảnh.");
            }

            if (file.Length > MaxFileSize)
            {
                throw new ArgumentException(
                    "Dung lượng ảnh không được vượt quá 2 MB.");
            }

            string extension = Path
                .GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Chỉ hỗ trợ ảnh JPG, JPEG, PNG và WebP.");
            }

            // Kiểm tra chữ ký định dạng file
            using (var stream = file.OpenReadStream())
            {
                byte[] header = new byte[12];

                int count = await stream.ReadAtLeastAsync(
                    header,
                    12,
                    throwOnEndOfStream: false);

                if (!IsValidImage(header, count, extension))
                {
                    throw new ArgumentException(
                        "Nội dung hình ảnh không hợp lệ.");
                }
            }

            // Tạo thư mục nếu chưa tồn tại
            string folder = GetPhysicalFolder(uploadPath);

            Directory.CreateDirectory(folder);

            // Tạo tên file duy nhất
            string fileName =
                Guid.NewGuid().ToString("N") + extension;

            string filePath =
                Path.Combine(folder, fileName);

            bool fileCreated = false;

            try
            {
                using var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew);

                fileCreated = true;

                await file.CopyToAsync(stream);
            }
            catch
            {
                if (fileCreated && File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }

            return uploadPath + fileName;
        }

        // ========================================
        // 5. KIỂM TRA ĐỊNH DẠNG ẢNH
        // ========================================

        private static bool IsValidImage(
            byte[] header,
            int count,
            string extension)
        {
            return extension switch
            {
                ".jpg" or ".jpeg" =>
                    count >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF,

                ".png" =>
                    count >= 8 &&
                    header.Take(8).SequenceEqual(
                        new byte[]
                        {
                            0x89, 0x50, 0x4E, 0x47,
                            0x0D, 0x0A, 0x1A, 0x0A
                        }),

                ".webp" =>
                    count >= 12 &&
                    header.Take(4).SequenceEqual(
                        new byte[] { 82, 73, 70, 70 }) &&
                    header.Skip(8).Take(4).SequenceEqual(
                        new byte[] { 87, 69, 66, 80 }),

                _ => false
            };
        }

        // ========================================
        // 6. XÓA ẢNH AN TOÀN
        // ========================================

        private void DeleteImage(
            string? imagePath,
            string uploadPath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            // Chỉ xóa ảnh trong đúng thư mục upload
            if (!imagePath.StartsWith(
                uploadPath,
                StringComparison.Ordinal))
                return;

            string fileName =
                Path.GetFileName(imagePath);

            // Ngăn truy cập đường dẫn ngoài thư mục
            if (imagePath != uploadPath + fileName)
                return;

            string extension =
                Path.GetExtension(fileName);

            if (!AllowedExtensions.Contains(extension))
                return;

            // Chỉ xóa file do hệ thống tạo
            if (!Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "N",
                out _))
                return;

            string folder =
                GetPhysicalFolder(uploadPath);

            string filePath =
                Path.Combine(folder, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        // ========================================
        // 7. CHUYỂN URL THÀNH ĐƯỜNG DẪN VẬT LÝ
        // ========================================

        private string GetPhysicalFolder(
            string uploadPath)
        {
            string relativePath = uploadPath
                .Trim('/')
                .Replace('/', Path.DirectorySeparatorChar);

            return Path.Combine(
                _environment.WebRootPath,
                relativePath);
        }
    }
}
