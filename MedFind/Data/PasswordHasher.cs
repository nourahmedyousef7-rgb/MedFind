// Data/PasswordHasher.cs - PBKDF2 (SHA-256), random 16-byte salt, 10,000 iterations
// Stored format: PBKDF2$<iterations>$<salt base64>$<hash base64>  (82 characters)
using System;
using System.Security.Cryptography;

namespace MedFind
{
    public static class PasswordHasher
    {
        const int Iterations = 10000, SaltSize = 16, HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            byte[] hash = Derive(password, salt, Iterations);
            return "PBKDF2$" + Iterations + "$" +
                   Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != "PBKDF2") return false;
            int iterations = int.Parse(parts[1]);
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Derive(password, salt, iterations);

            int diff = expected.Length ^ actual.Length;     // compare every byte
            for (int i = 0; i < Math.Min(expected.Length, actual.Length); i++)
                diff |= expected[i] ^ actual[i];
            return diff == 0;
        }

        static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var k = new Rfc2898DeriveBytes(password, salt, iterations,
                                                  HashAlgorithmName.SHA256))
                return k.GetBytes(HashSize);
        }
    }
}
