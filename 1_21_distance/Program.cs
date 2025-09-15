namespace _1_21_distance;

class Program
{
    static void Main(string[] args)
    {
        var dist = new Distance(1, 2);
        dist.Report();
    }
}

class Distance
{
    private readonly double x1, x2, distance;

    public void Report()
    {
        //x1 = 100; // readonly 로 변경 불가. 
        Console.WriteLine($"{x1} {x2} {distance}");
    }

    public Distance(double x1, double x2)
    {
        this.x1 = x1;
        this.x2 = x2;
        this.distance = Math.Abs(x2 - x1);
    }
}