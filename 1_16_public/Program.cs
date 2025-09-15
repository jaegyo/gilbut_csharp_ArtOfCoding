using System.Security.AccessControl;

namespace _1_16_public;

class Program
{
    static void Main(string[] args)
    {
        var p = new  Product();
        
        // 오래 구조는 맘에 안드는 구조..
        p.Length = 1;
        Console.WriteLine(p.Length);
    }
}

class Product
{
    private double length;

    public double Length
    {
        get => length * 2.54;
        set => length = value / 2.54;
    }
}