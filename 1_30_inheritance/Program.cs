namespace _1_30_inheritance;

class Program
{
    static void Main(string[] args)
    {
        // factory pattern. 
        var dog = WildDog.Create();
        dog.sit();
    }
}

internal class WildDog
{
    public static WildDog Create()
    {
        Console.WriteLine("new WildDog Instance 생성.");
        return new  WildDog();
    }

    public void sit()
    {
        Console.WriteLine("앉아");
    }
}
