namespace _2_12;

class Program
{
    static void Main(string[] args)
    {
        // int[] 전용
        // 메모리에 모두 올리고 시작한다. 실제 연산에서는 100개만 사용하는데.. 
        int[] ar = Enumerable.Range(0,10000).ToArray();
        Console.WriteLine(calc100Average(ar));

        var en = Enumerable.Range(0, 10000);
        Console.WriteLine(calc100Average2(en));

    }

    private static double calc100Average2(IEnumerable<int> en)
    {
        return en.Take(100).Average();
    }

    private static double calc100Average(int[] ar)
    {
        return ar.Take(100).Average();
    }
}