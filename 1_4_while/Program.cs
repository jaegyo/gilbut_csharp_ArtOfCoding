namespace _1_4_while;

class Program
{
    static void Main(string[] args)
    {
        int a = 1;
        if (a == 1)
        {
            int b = a * 2;
            if(b <= 0) Console.WriteLine(b);
        }

        // for (;;)
        // {
        //     while (a == 1)
        //     {
        //         int b = a * 2;
        //         if (b == 2) break;
        //         Console.WriteLine(b);
        //         break;
        //     }
        //     Console.WriteLine("done");
        // }
        
        
        Console.WriteLine("All Done");
    }
}