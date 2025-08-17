using System.Security.Cryptography;

namespace FypProject.Models
{
    public class PasswordGenerator
    {
        public static string GeneratePassword(int length = 8)
        {
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "!@#$%^&*()-_=+[]{}";

            string allChars = upper + lower + digits + special;
            RandomNumberGenerator rng = RandomNumberGenerator.Create();

            char[] password = new char[length];
            byte[] randomBytes = new byte[length];

            // Ensure at least one character from each character set
            password[0] = upper[GetRandomNumber(rng, upper.Length)];
            password[1] = lower[GetRandomNumber(rng, lower.Length)];
            password[2] = digits[GetRandomNumber(rng, digits.Length)];
            password[3] = special[GetRandomNumber(rng, special.Length)];

            // Fill remaining characters
            rng.GetBytes(randomBytes);
            for (int i = 4; i < length; i++)
            {
                password[i] = allChars[GetRandomNumber(rng, allChars.Length)];
            }

            // Shuffle to randomize character positions
            return new string(password.OrderBy(x => Guid.NewGuid()).ToArray());
        }

        private static int GetRandomNumber(RandomNumberGenerator rng, int max)
        {
            byte[] buffer = new byte[4];
            int value;
            do
            {
                rng.GetBytes(buffer);
                value = BitConverter.ToInt32(buffer, 0) & int.MaxValue;
            } while (value >= max * (int.MaxValue / max));
            return value % max;
        }
    }
}
