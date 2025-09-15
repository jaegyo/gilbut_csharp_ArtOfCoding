namespace linqOfType;

class Program
{
    static void Main(string[] args)
    {
        string[] words = ["the", "quick", "brown", "fox", "jumps"];

        // 1안
        // IEnumerable<string> query = from word in words
        //     where word.Length == 3
        //     select word;

        // 2안 linq
        IEnumerable<string> query = words
            .Where(word => word.Length == 3)
            .Select(word => word);

        foreach (var s in query)
        {
            Console.WriteLine(s);
        }

        // 3안 linq
        foreach (var s in words.Where(word => word.Length == 3))
            Console.WriteLine(s);
    }
}