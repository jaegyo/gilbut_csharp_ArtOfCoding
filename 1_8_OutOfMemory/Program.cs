namespace _1_8_OutOfMemory;

class Program
{
    static void Main(string[] args)
    {
        var list = new List<SimpleSum>();
        for (int i = 0; i < 100000; i++)
        {
            list.Add(new SimpleSum(10000));
        }

        // MakeSquares();
    }

    private static void MakeSquares()
    {
        IEnumerable<int> squares = Enumerable.Range(0, 10).Select(i => i * i);
        foreach (var square in squares)
        {
            Console.WriteLine(square);
        }
    }
}

class SimpleSum
{
    private int[] array;
    private int sum;

    void calc()
    {
        sum = array.Sum();
    }

    public SimpleSum(int max)
    {
        // 지정된 범위내에서 정수 시퀀수 생성
        array = Enumerable.Range(0, max).ToArray();
        calc();
        array = null;
    }
}

class SimpleSum2
{
    private Func<int> GetSum;
    private Func<int> GetSum2;

    public SimpleSum2(int max)
    {
        // 기존안 ---
        int[] array = Enumerable.Range(0, max).ToArray();
        // GetSum = () =>
        // {
        //     return array.Sum();
        // };

        // 람다로 처리하고 있다. 따라서 개선을 하면  int[] 보다는 Enumerable로 처리한다
        GetSum = () => array.Sum();


        // 개선안 ---
        IEnumerable<int> enumAll = Enumerable.Range(0, max);
        GetSum2 = () => enumAll.Sum();
    }
}