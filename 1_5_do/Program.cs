using System.Diagnostics;
using System.Globalization;

namespace _1_5_do;

class Program
{
    static void Main(string[] args)
    {
        sample(9);
        sample(-1);
    }

    private static void sample(int i)
    {
        // while(i >= 0) Console.Write(i--);

        do
        {
            Console.Write(i--);
        } while (i >= 0);
    }
}