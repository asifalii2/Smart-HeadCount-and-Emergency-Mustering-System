using System.Numerics;

namespace FypProject.Utility.Helper
{
    public class HelperSection
    {
        private static Random rand = new Random();
        public static string generateUniQueNumber()
        {
            byte[] bytes = Guid.NewGuid().ToByteArray();

            BigInteger bigInt = new BigInteger(bytes);

            bigInt = BigInteger.Abs(bigInt);

            string numberString = bigInt.ToString();

            string eightDigitNumber = numberString.Substring(0, Math.Min(12, numberString.Length));

            return "SHEMS-"+eightDigitNumber;
        }

        public static int GetRandomNumberBetween50And100()
        {
            return rand.Next(50, 101); // 101 is exclusive, so this returns 50–100 inclusive
        }

        public static string RemoveString(string value)
        {
            return value.Replace("SHEMS-", "");
        }

        public static async Task<string> ConvertIFormFileToBase64Async(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                var fileBytes = memoryStream.ToArray();
                var base64 = Convert.ToBase64String(fileBytes);

                // Get the content type (e.g., "image/jpeg")
                var contentType = file.ContentType;

                // Format as data URI
                return $"data:{contentType};base64,{base64}";
            }
        }
    }
}
