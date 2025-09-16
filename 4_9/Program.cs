namespace _4_9;

class Program
{
    static void Main(string[] args)
    {
        using var s = new Sample(); // 변수 범위가 자동으로 using 범위. 
                                    // 변수 범위가 끝나면 dispose호출. 
        if (!s.Work())
        {
            return;
        }
    }
}

class Counter
{
    public int Count { get; set; }

    public void Decreament()
    {
        Count--;
    }
}
class Sample : IDisposable
{
    static Counter count = new Counter();

    public Sample()
    {
        count.Count++;
    }

    public bool Work()
    {
        count = null;
        return false;
    }

    public void Dispose()
    {
        // TODO 관리되는 리소스를 여기에 릴리스
        if (count is not null)
            count.Count--;
        
        // 아래처럼 사용은 안됨. 
        // count?.Count--;

        // 대안
        count?.Decreament();

    }
}