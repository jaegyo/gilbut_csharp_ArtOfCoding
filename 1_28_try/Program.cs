namespace _1_28_try;

class Program
{
    static void Main(string[] args)
    {
        string x = "123x";
        int.TryParse(x, out int z);
        Console.WriteLine(z);
        
    }
}