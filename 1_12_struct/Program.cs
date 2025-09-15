namespace _1_12_struct;

class Program
{
    static void Main(string[] args)
    {
        var start = DateTime.Now;
        double sum = 0;
        for (int i = 0; i < 1000000; i++)
        {
            sum += calc(new TenNumbers());
        }

        Console.WriteLine(sum);
        Console.WriteLine($"소요시간 : {DateTime.Now - start}");
        // struct .102
        // class 0.79
    }

    static double calc(TenNumbers t)
    {
        return t.t0 + t.t1 + t.t2 + t.t3 + t.t4;
    }
}

// struct의 경우, 값복사
// class 의 경우, 참조복사

// struct TenNumbers
class TenNumbers
{
    public double t0, t1, t2, t3, t4;
}