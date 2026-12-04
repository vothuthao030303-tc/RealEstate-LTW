namespace RealEstate.Helpers
{
    public static class ImageUrlHelper
    {
        public const string Fallback = "~/images/no-image.svg";
        public static bool IsValid(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;
            url = url.Trim();
            // Không chấp nhận ký tự điều khiển hoặc đường dẫn dùng dấu gạch ngược
            if (url.Any(char.IsControl) || url.Contains('\\'))
            {
                return false;
            }
            // Không chấp nhận URL dạng //domain
            if (url.StartsWith("//"))
                return false;
            // URL hình ảnh bên ngoài
            if (Uri.TryCreate(url, UriKind.Absolute, out var absoluteUri))
            {
                if (absoluteUri.Scheme == Uri.UriSchemeHttps || absoluteUri.Scheme == Uri.UriSchemeHttp)
                {
                    return !string.IsNullOrWhiteSpace(
                        absoluteUri.Host);
                }
            }
            // Đường dẫn hình ảnh nội bộ
            string localPath = url;
            if (localPath.StartsWith("~/"))
                localPath = localPath[2..];
            else if (localPath.StartsWith("/"))
                localPath = localPath[1..];
            // Kiểm tra đường dẫn đã giải mã
            string decodedPath = Uri.UnescapeDataString(localPath);
            if (decodedPath.Contains(':') || decodedPath.Contains('\\')
                || decodedPath.Contains('%') || decodedPath.Any(char.IsControl)
                || decodedPath.Split('/').Any(part => part == ".." || part == "."))
            {
                return false;
            }
            return decodedPath.StartsWith(
                    "images/",
                    StringComparison.OrdinalIgnoreCase)
                || decodedPath.StartsWith(
                    "uploads/properties/",
                    StringComparison.OrdinalIgnoreCase)
                || decodedPath.StartsWith(
                    "uploads/categories/",
                    StringComparison.OrdinalIgnoreCase);
        }

        public static string Normalize(string? url)
        {
            if (!IsValid(url))
                return Fallback;
            string value = url!.Trim();
            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }
            if (value.StartsWith("~/"))
                return value;
            return "~/" + value.TrimStart('/');
        }
    }
}