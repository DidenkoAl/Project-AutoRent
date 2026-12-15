using System.Security.Cryptography;

namespace AutoRent.Services
{
    /// <summary>
    /// Хэширование паролей сотрудников: PBKDF2 (HMAC-SHA256, 100 000 итераций) с уникальной солью.
    /// В базе хранятся только хэш и соль, сам пароль не сохраняется.
    /// </summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static (string Hash, string Salt) Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        /// <summary>Проверка пароля; сравнение за постоянное время.</summary>
        public static bool Verify(string password, string hash, string salt)
        {
            try
            {
                byte[] expected = Convert.FromBase64String(hash);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password ?? "", Convert.FromBase64String(salt), Iterations,
                    HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
