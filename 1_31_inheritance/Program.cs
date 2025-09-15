namespace _1_31_inheritance;

class Program
{
    static void Main(string[] args)
    {
        Me me = new Me();       // me instance를 만들고. 
        Money jigap = me.jigap; // me jigap을 money에 할당.
    }
}

class Money
{
    public int MoneyInPocket { get; set; }
}

// 관계를 설명하면 me는 money의 is 관계가 아님. 
//                           has 관계임.  위임 관계. delegate 
class Me : Money
{
    public Money jigap { get; private set; }

    public Me()
    {
        jigap = new Money();
    }

    public void OnSubway()
    {
        if(MoneyInPocket < 100) Console.WriteLine("돈이 모자라.");
    }
}