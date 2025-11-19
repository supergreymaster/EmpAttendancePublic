using System.Security.Cryptography;
using System.Text;

namespace EmpAttendance.Auth.Api.Security
{
    public class Pbkdf2PasswordHasher : IPasswordHasher
    {
        private const int Iterations = 100_000;
        private const int SaltSize = 16; // bytes
        private const int KeySize = 32;  // bytes

        public string Hash(string password)
        {
            // генерируем соль
            var salt = RandomNumberGenerator.GetBytes(SaltSize);

            // считаем хеш
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            var saltBase64 = Convert.ToBase64String(salt);
            var hashBase64 = Convert.ToBase64String(hash);

            // формат: алгоритм|итерации|соль|хеш
            return $"pbkdf2|{Iterations}|{saltBase64}|{hashBase64}";
        }

        public bool Verify(string password, string passwordHash)
        {
            try
            {
                var parts = passwordHash.Split('|');
                if (parts.Length != 4) return false;

                var iterations = int.Parse(parts[1]);
                var salt = Convert.FromBase64String(parts[2]);
                var hash = Convert.FromBase64String(parts[3]);

                var testHash = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(password),
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    hash.Length);

                return CryptographicOperations.FixedTimeEquals(hash, testHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
