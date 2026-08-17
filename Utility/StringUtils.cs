
namespace Hospital_Management_System.Utility
{
    public delegate (string prefix, int number) IdSplitter(string input);

    public class StringUtils
    {
        public static (string prefix, int number) SplitId(string input)
        {
            int digitIndex = input.IndexOfAny("0123456789".ToCharArray());
            if (digitIndex == -1) return (input, 0);

            return (input[..digitIndex], int.Parse(input[digitIndex..]));
        }
        public static string generatePassword(int size)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, size)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
