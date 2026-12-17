using System.Security.Cryptography;
using System.Text;
using Nove.Interfaces;

namespace Nove.Helpers
{
    public class Sha256PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new StringBuilder(64);
                foreach (byte b in bytes) sb.Append(b.ToString("X2"));   // uppercase = matches SQL CONVERT(..., HASHBYTES(...), 2)
                return sb.ToString();
            }
        }
    }
}
