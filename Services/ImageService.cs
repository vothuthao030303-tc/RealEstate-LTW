
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using RealEstate.Services.Interfaces;

namespace RealEstate.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 2 * 1024 * 1024;

        private const string UploadPath = "/uploads/categories/";

        private static readonly string[] AllowedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadCategoryImageAsync(
            IFormFile file)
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

            string extension = Path.GetExtension(file.FileName)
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
                    header, 12, throwOnEndOfStream: false);

                if (!IsValidImage(header, count, extension))
                {
                    throw new ArgumentException(
                        "Nội dung hình ảnh không hợp lệ.");
                }
            }

            string folder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "categories");

            Directory.CreateDirectory(folder);

            string fileName =
                Guid.NewGuid().ToString("N") + extension;

            string filePath = Path.Combine(folder, fileName);

            try
            {
                using var stream = new FileStream(
                    filePath, FileMode.CreateNew);

                await file.CopyToAsync(stream);
            }
            catch
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }

            return UploadPath + fileName;
        }

        private static bool IsValidImage(
            byte[] header, int count, string extension)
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

        public void DeleteCategoryImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            if (!imagePath.StartsWith(
                UploadPath, StringComparison.Ordinal))
                return;

            string fileName = Path.GetFileName(imagePath);

            if (imagePath != UploadPath + fileName)
                return;

            string extension = Path.GetExtension(fileName);

            if (!AllowedExtensions.Contains(extension))
                return;

            if (!Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "N", out _))
                return;

            string filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "categories",
                fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
