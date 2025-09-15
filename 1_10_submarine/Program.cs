namespace _1_10_submarine;

class Program
{
    static void Main(string[] args)
    {
        // 교재에서 먼가를 하려는것은 알겠는데. 정확히 전달되지 않는다. 
        BaseShip[] list =
        {
            new Submarine(30),
            new Cruiser(10, 20),
            new Cruiser(20, 1),
        };

        int sum = 0;
        int sum2 = 0;

        // 1안
        // 메모리 추가 사용 없음. 
        foreach (var item in list)
        {
            // 명시적으로 type 확인후 casting 처리
            if (item is Cruiser cruiser)
                sum += cruiser.Females;
        }

        Console.WriteLine(sum);

        // 2안. linq 처리
        // list에서 cruiser type만 filter. linq 처리,  return IEnumerable<Cruiser> 
        foreach (var item in list.OfType<Cruiser>())
        {
            sum2 += item.Females;
        }

        Console.WriteLine(sum2);
    }
}

class BaseShip
{
    // private   class 내부에서만 접근가능. 
    // protected class 내부, 상속받은 class 에서 접근 가능. 
    public int Males { get; protected set; }
}

class Submarine : BaseShip
{
    public Submarine(int m)
    {
        Males = m;
    }
}

class Cruiser : BaseShip
{
    public int Females { get; private set; }

    public Cruiser(int m, int f)
    {
        Males = m;
        Females = f;
    }
}