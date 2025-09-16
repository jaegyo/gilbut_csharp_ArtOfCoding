namespace _4_10;

class Program
{
    static void Main(string[] args)
    {
        DateTime start = DateTime.Now;
        int count = 0;
        for (int i = 0; i < 10; i++)
        {
            foreach (var item in Enumerable.Range(0, 128).Select(c => (char)c))
            {
                try
                {
File.WriteAllText(item.ToString(), "<UNK>");
                }
                catch (Exception e)
                {
                    count++;
                }
            }
        }

        Console.WriteLine($"Fail to create file {count} files");
        Console.WriteLine(DateTime.Now - start);
    }
}