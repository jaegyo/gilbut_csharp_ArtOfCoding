namespace _1_23_class;

class Program
{
    static void Main(string[] args)
    {
        var PurchaseList = new List<Item>();
        int money = 500;
        PurchaseList.Add(new Hamburger());
        if (money >= 400)
        {
            var potato = new Potato();
            PurchaseList.Add(potato);
        }

        Console.WriteLine($"구입한 물건은 {PurchaseList.Count()} [{PurchaseList.Select(c=> c.Price).Sum()}] 입니다.");
        foreach (var item in PurchaseList.OfType<Potato>()) Console.WriteLine("감자를 사주셔서 감사.&&");
        
    }
}

class Item
{
    public int Price { get;  protected set; }   // protected class 내부, 상속받은 class에서 접근 가능. 
}
class Potato : Item
{
    public Potato()
    {
        Price = 100;
    }
}

class Hamburger : Item
{
    public Hamburger()
    {
        Price = 300;
    }
}
