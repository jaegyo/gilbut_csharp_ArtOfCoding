namespace _1_4_while;

class Program
{
    static void Main(string[] args)
    {
        int a = 1;
        if (a == 1)
        {
            int b = a * 2;

            // 교재 조건이 한눈에 안들어오는 조건임 (아마도 번역할때 )
            // goto 구문 대신 if 조건으로 처리함. 
            if (b <= 0) Console.WriteLine(b);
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