using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Helper
{
    public class HashHelper
    {
        public static string GetSHA1Hash(string text)
        {
            if (string.IsNullOrEmpty(text) == true)
            {
                return string.Empty;
            }

            SHA1 sha1 = SHA1.Create();
            byte[] hashData = sha1.ComputeHash(Encoding.UTF8.GetBytes(text));
            StringBuilder returnValue = new StringBuilder();
            for (int i = 0; i < hashData.Length; i++)
            {
                returnValue.Append(hashData[i].ToString("X2"));
            }
            return returnValue.ToString();
        }

        // Faz 6 — V2 hash (SHA256 + per-user salt). HashV2 = base64(SHA256(salt + password))
        public static string GenerateSalt(int sizeBytes = 16)
        {
            var bytes = new byte[sizeBytes];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        public static string GetSHA256SaltedHash(string password, string saltBase64)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;
            var saltBytes = Convert.FromBase64String(saltBase64);
            var passwordBytes = Encoding.UTF8.GetBytes(password);
            var combined = new byte[saltBytes.Length + passwordBytes.Length];
            Buffer.BlockCopy(saltBytes, 0, combined, 0, saltBytes.Length);
            Buffer.BlockCopy(passwordBytes, 0, combined, saltBytes.Length, passwordBytes.Length);
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(combined);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Login akışı: önce V2 dener (UserPasswordV2 + PasswordSalt),
        /// V2 yoksa V1 (SHA1 UserPassword) ile karşılaştır.
        /// V1 doğruysa otomatik V2'ye migrate et (caller User entity'sini güncelleyip SaveChanges yapar).
        /// </summary>
        public static bool VerifyPasswordDualHash(
            string typedPassword,
            string userPasswordV1Sha1,
            string userPasswordV2,
            string passwordSalt)
        {
            if (string.IsNullOrEmpty(typedPassword)) return false;

            // V2 öncelikli
            if (!string.IsNullOrEmpty(userPasswordV2) && !string.IsNullOrEmpty(passwordSalt))
            {
                try
                {
                    var computed = GetSHA256SaltedHash(typedPassword, passwordSalt);
                    return computed == userPasswordV2;
                }
                catch { /* salt format hatası — V1'e düş */ }
            }

            // V1 fallback (mevcut SHA1 X2 uppercase format)
            if (!string.IsNullOrEmpty(userPasswordV1Sha1))
            {
                var computedV1 = GetSHA1Hash(typedPassword);
                return computedV1 == userPasswordV1Sha1;
            }

            return false;
        }

        /// <summary>Yeni şifre belirleme — V2'yi (UserPasswordV2 + PasswordSalt) üretir, V1'i null yapmak caller sorumluluğunda.</summary>
        public static (string HashV2, string Salt) NewPasswordV2(string password)
        {
            var salt = GenerateSalt();
            var hash = GetSHA256SaltedHash(password, salt);
            return (hash, salt);
        }
    }
}
