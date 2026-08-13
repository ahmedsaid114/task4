namespace Exception_handling
{
    

    class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Enter integers separated by spaces: ");

                string input = Console.ReadLine();

                string[] numbers = input.Split(' ');

                HashSet<int> uniqueNumbers = new HashSet<int>();

                foreach (string number in numbers)
                {
                    int value = int.Parse(number);

                    if (!uniqueNumbers.Add(value))
                    {
                        throw new Exception($"Duplicate number found: {value}");
                    }
                }

                Console.WriteLine("No duplicates found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
