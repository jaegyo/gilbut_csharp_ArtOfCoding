namespace ForCalcExample;

class Program
{
    delegate int Calc(int x, int y);

    static void Main(string[] args)
    {
        //
        ICal calc = new CalcClass();
        doCalc(calc);

        //
        doCalc2((x, y) => x + y / 2);
        doCalc3((x, y) => x + y / 2);
    }

    static void doCalc2(Calc calc)
    {
        Console.WriteLine(calc(2, 6));
    }

    static void doCalc3(Func<int, int, int> calc)
    {
        Console.WriteLine(calc(3, 6));
    }

    private static void doCalc(ICal calc)
    {
        Console.WriteLine(calc.Calc(2, 6));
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