namespace Exception_handling1
{

    class Program
    {
        static void CheckVowels(string text)
        {
            string vowels = "aeiouAEIOU";

            foreach (char c in text)
            {
                if (vowels.Contains(c))
                {
                    return;
                }
            }

            throw new Exception("The string does not contain any vowels.");
        }

        static void Main()
        {
            try
            {
                Console.Write("Enter a string: ");
                string text = Console.ReadLine();

                CheckVowels(text);

                Console.WriteLine("The string contains a vowel.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
