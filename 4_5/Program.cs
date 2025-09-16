namespace _4_5;

class Program
{
    static void Main(string[] args)
    {
        object a = "hello";
        if (a is string)
        {
            var b = a as string;
            if (b != null)
            {
                Console.WriteLine(b);
            }
        }

        if (a is string strA)
        {
            var b = strA;
            Console.WriteLine(b);
        }
        
    }
}