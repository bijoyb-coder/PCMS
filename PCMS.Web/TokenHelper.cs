using System.Security.Cryptography;
using System.Text;

namespace PCMS.Web
{
    public static class TokenHelper
    {
        private static readonly string SecretKey = "BCA!@~2595ERTHSOMAKSNEMXFGY";

        // Keep track of already used tokens (for demo only; replace with DB/cache in production)
        private static readonly HashSet<string> UsedTokens = new();
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(5);

        // Generate a token: UserId|CollegeId|IssuedAt
        public static string GenerateToken(string userId, string collegeId)
        {
            var payload = $"{userId}|{collegeId}|{DateTime.UtcNow.Ticks}";
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));

            return $"{Convert.ToBase64String(payloadBytes)}.{hash}";
        }

        // Validate token: checks tampering, expiry, and single-use
        public static (string UserId, string CollegeId)? ValidateToken(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;

            // Prevent reuse
            if (UsedTokens.Contains(token))
                return null;

            var parts = token.Split('.');
            if (parts.Length != 2) return null;

            var payloadBytes = Convert.FromBase64String(parts[0]);
            var payload = Encoding.UTF8.GetString(payloadBytes);

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
            if (computedHash != parts[1]) return null; // tampered

            var fields = payload.Split('|');
            if (fields.Length != 3) return null;

            var userId = fields[0];
            var collegeId = fields[1];
            var ticks = long.Parse(fields[2]);
            var issuedAt = new DateTime(ticks, DateTimeKind.Utc);

            // Expiry check
            if (DateTime.UtcNow - issuedAt > TokenLifetime)
                return null;

            // Mark token as used
            UsedTokens.Add(token);

            return (userId, collegeId);
        }
    }
}
