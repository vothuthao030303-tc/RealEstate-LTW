namespace RealEstate.Helpers;
public static class AmenityIconHelper
{
    public static bool IsOnline(string? value) => Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && !string.IsNullOrEmpty(uri.Host) && string.IsNullOrEmpty(uri.UserInfo);
    public static bool IsAllowed(string? value) => string.IsNullOrWhiteSpace(value) || IsOnline(value) || System.Text.RegularExpressions.Regex.IsMatch(value, @"^[a-zA-Z0-9 _-]+$");
}
