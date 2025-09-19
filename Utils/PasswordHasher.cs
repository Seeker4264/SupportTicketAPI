using System.Security.Cryptography;

namespace SupportTicketAPI.Utils
{
    public sealed class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        private readonly HashAlgorithmName Algoritm = HashAlgorithmName.SHA256;

        public string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algoritm, HashSize);

            return $"{Convert.ToHexString(hash)}.{Convert.ToHexString(salt)}";
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var parts = hashedPassword.Split('.', 2);
            if (parts.Length != 2)
            {
                throw new FormatException("Unexpected hash format. Should be formatted as '{hash}.{salt}'");
            }
            byte[] hash = Convert.FromHexString(parts[0]);
            byte[] salt = Convert.FromHexString(parts[1]);
            byte[] hashToCompare = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algoritm, HashSize);
            return CryptographicOperations.FixedTimeEquals(hash, hashToCompare) ? true : false;
        }
    }
}
