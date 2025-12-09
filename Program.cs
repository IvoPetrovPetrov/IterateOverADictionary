namespace IterateOverADictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> studentsBook = new Dictionary<string, int>()
            {
                { "Ivo", 1 },
                { "Bobi", 11 },
                { "Mariya", 21 },
                { "Petar", 30 }
            };
            Console.WriteLine("The name and the number of each students are: ");
            foreach (KeyValuePair<string, int> pair in studentsBook)
            {
                Console.WriteLine($"{pair.Key} - {pair.Value}");
            }
        }
    }
}
