namespace _1_15_class;

class Program
{
    static void Main(string[] args)
    {
        Customer.Add("전세계");
        Product.Add("aaa");
        Product.Add("bbb");

        Console.WriteLine(new string('-', 50));
        Customer.Show();
        Console.WriteLine(new string('-', 50));
        Product.Show();
    }
}

class Customer
{
    private static List<string> customers = new();

    public static void Add(string customer)
    {
        customers.Add(customer);
    }

    public static void Show()
    {
        customers.ForEach(c => Console.WriteLine(c));
    }
}

class Product
{
    private static List<string> products = new();

    public static void Add(string product)
    {
        products.Add(product);
    }

    public static void Show()
    {
        products.ForEach(p => Console.WriteLine(p));
    }
}