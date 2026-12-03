using System.Security.Cryptography;
using System.Text;

namespace RealEstate.Helpers
{
    public static class AccountSecurityHelper
    {
        public const string PasswordVersionClaim = "homeviet:password_version";
        public static string CreatePasswordVersion(string passwordHash)
        {
            var bytes = Encoding.UTF8.GetBytes(passwordHash);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
