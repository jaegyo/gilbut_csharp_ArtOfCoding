namespace csharp.com.myCompany;

class Program
{
    static void Main(string[] args)
    {
        ICal calc = new CalcClass();
        doCalc(calc);
    }

    private static void doCalc(ICal calc)
    {
        Console.WriteLine(calc.Calc(2,6));
    }
}

internal interface ICal
{
    int Calc(int x, int y);
}

internal class CalcClass : ICal
{
    public int Calc(int x, int y)
    {
        return x + y / 2;
    }
}