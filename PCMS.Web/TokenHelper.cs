using System.Security.Cryptography;
using System.Text;

namespace PCMS.Web
{
    public static class TokenHelper
    {
        private static readonly string SecretKey = "BCA!@~2595ERTHSOMAKSNEMXFGY";

        public static (string UserId, string CollegeId)? ValidateToken(string token)
        {
            var parts = token.Split('.');
            if (parts.Length != 2) return null;

            var payloadBytes = Convert.FromBase64String(parts[0]);
            var payload = Encoding.UTF8.GetString(payloadBytes);

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));

            if (computedHash != parts[1]) return null; // tampered

            var fields = payload.Split('|');
            return (fields[0], fields[1]); // UserId, CollegeId
        }
    }

}
