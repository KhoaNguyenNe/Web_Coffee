using System.Text;

namespace WebBanCaPhe.Helpers
{
    public class ThietLap
    {
        public static string GenerateRandomKey(int length = 10)
        {
            var pattern = @"qQwWeErRtTyYuUiIoOpPaAsSdDfFgGhHjJkKlLzZxXcCvVbBnNmM!@#$%^&*";

            var key = new StringBuilder();
            var random = new Random();
            for (int i = 0; i < length; i++)
            {
                key.Append(pattern[random.Next(0, pattern.Length)]);
            }

            return key.ToString();
        }
    }
}
