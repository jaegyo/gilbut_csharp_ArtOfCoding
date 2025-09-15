namespace _1_26_virtual;

class Program
{
    delegate int PriceCalc(int price);
    
    static void Main(string[] args)
    {
        // 장점 : 가격 계산 로직을 외부에서 주입. 
        // product class 에서는 계산방법을 몰라도 됨. 
        var p = new Product(n => n * 8 / 10);   // instance 에 람다식 전달

        // 2안 method를 delegate로 넘김. 
        // var p = new Product(Discount);

        // 3안 익명 mehtod
        // var p = new Product(delegate(int n) { return n * 8 / 10; });

        // // 4안 delegate 선언. 
        // PriceCalc calc = Discount;
        // var p = new Product(calc);
        
        Console.WriteLine(p.CalcPrice(100));
    }

    private static int Discount(int price)
    {
        return price * 8/10;
    }
}

class Product
{
    // 계산식을 담을수 있는 변수
    private Func<int, int> exp;

    public Product(Func<int, int> exp)
    {
        this.exp = exp;
    }

    public int CalcPrice(int basePrice)
    {
        return exp(basePrice);
    }
}