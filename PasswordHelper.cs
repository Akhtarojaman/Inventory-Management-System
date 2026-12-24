using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagment
{
    using System;
    using System.Security.Cryptography;

    namespace InventoryManagment
    {
        public static class PasswordHelper
        {
            public static byte[] GenerateSalt()
            {
                byte[] salt = new byte[16];

                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                return salt;
            }

            public static byte[] HashPassword(
                string password, byte[] salt)
            {
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, 600000,
                    HashAlgorithmName.SHA256))
                {
                    return pbkdf2.GetBytes(32);
                }
            }

            public static bool VerifyPassword(
                string password, byte[] salt,
                byte[] storedHash)
            {
                byte[] newHash = HashPassword(password, salt);

                if (newHash.Length != storedHash.Length)
                    return false;

                int difference = 0;

                for (int i = 0; i < newHash.Length; i++)
                {
                    difference |= newHash[i] ^ storedHash[i];
                }

                return difference == 0;
            }
        }
    }
}
