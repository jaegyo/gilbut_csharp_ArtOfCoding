namespace _1_20_const;

class Program
{
    private const double avogadro = 6.02E23;

    static void Main(string[] args)
    {
        double mol = 10;

        Console.WriteLine($"{mol} mod의 물에 포함되는 물분자 {mol * avogadro} 개");
    }
}