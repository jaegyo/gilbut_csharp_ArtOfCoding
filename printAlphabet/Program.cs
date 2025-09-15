namespace printAlphabet;

class Program
{
    static void Main(string[] args)
    {
        b(1);
    }

    private static void b(int i)
    {
        Console.WriteLine((char)(i+'a'));
    }
}