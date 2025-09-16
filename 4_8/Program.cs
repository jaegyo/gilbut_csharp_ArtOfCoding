using System.Diagnostics;

namespace _4_8;

class Program
{
    static void Main(string[] args)
    {
        for (int i = -5; i < 5; i++)
        {
            if (i != 0)
                Console.WriteLine($"{i} - {calc(10, i)}");
        }

        // //
        // int value = -1;
        // Trace.Assert(value>=0, "value는 음수가 될수 없음", $"현재 값 : {value}");
        // Console.WriteLine("---");

    }

    private static double calc(int x, int y)
    {
        // // 한번도 실행되지 않음. 
        // if (y == 0)
        // {
        //     Console.WriteLine("Warning : y is zero");
        //     // return 0;
        // }

        // debug, logging 을 위해 조건을 검사.
        Trace.Assert(y != 0, "calc method requires y!=0");

        return (double)x / (double)y;
    }
}