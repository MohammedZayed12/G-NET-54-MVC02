using System.Security.Cryptography;
using System.Text;

namespace GymManagement.Security
{
    public class QrTokenService
    {
        private readonly byte[] _key;

        public QrTokenService(IConfiguration configuration)
        {
            var secret = configuration["Qr:SigningKey"];
            if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            {
                throw new InvalidOperationException(
                    "Qr:SigningKey must be configured with at least 32 bytes using a secret store or environment variable.");
            }

            _key = Encoding.UTF8.GetBytes(secret);
        }

        public string Create(int memberId, TimeSpan lifetime)
        {
            var expires = DateTimeOffset.UtcNow.Add(lifetime).ToUnixTimeSeconds();
            var payload = $"{memberId}.{expires}";
            return $"{payload}.{Sign(payload)}";
        }

        public bool TryRead(string? token, out int memberId, out string? error)
        {
            memberId = 0;
            error = "This QR code is not valid.";
            if (string.IsNullOrWhiteSpace(token))
                return false;

            var parts = token.Trim().Split('.');
            if (parts.Length != 3 || !int.TryParse(parts[0], out memberId) || !long.TryParse(parts[1], out var expires))
                return false;

            var expected = Sign($"{parts[0]}.{parts[1]}");
            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(parts[2])))
            {
                error = "This QR code signature does not match.";
                return false;
            }

            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expires)
            {
                error = "This QR code has expired. Ask the member to refresh it.";
                return false;
            }

            error = null;
            return true;
        }

        private string Sign(string payload)
        {
            using var hmac = new HMACSHA256(_key);
            return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
        }
    }
}
