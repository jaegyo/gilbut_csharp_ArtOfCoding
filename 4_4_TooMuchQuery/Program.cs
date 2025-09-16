namespace _4_4_TooMuchQuery;

class Program
{
    static void Main(string[] args)
    {
        var start = DateTime.Now;
        var ar = Enumerable.Range(0, 100000);   // 열거 개체
        int sum = 0;
        for (int i = 0; i < ar.Count(); i++)                 // loop 가 반복될때 마다 개체 생성.
        {
            sum = sum/2+ar.ElementAt(i);
        }

        Console.WriteLine(sum);
        Console.WriteLine(DateTime.Now - start);
        
        
        
        start = DateTime.Now;
        var ar1 = Enumerable.Range(0, 100000).ToArray();    // array
        int sum1 = 0;
        for (int i = 0; i < ar1.Count(); i++)                   // 이미 생성된 array에 대해 순회
        {
            sum1 = sum1/2+ar1.ElementAt(i);
        }

        Console.WriteLine(sum1);
        Console.WriteLine(DateTime.Now - start);

        
    }
}