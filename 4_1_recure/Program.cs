namespace _4_1_recure;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine(recure(Enumerable.Range(0,32767).ToArray()));
        
        // Enumerable 지연실행후 
        // ToArray 로 배열array 생성. 
        Console.WriteLine(loop(Enumerable.Range(0,32767).ToArray()));
        
        // 배열로 만들지 않고. 지연 실행된 시퀀스 직접 순회
        Console.WriteLine(Enumerable.Range(0,32767).Sum());
    }

    private static int loop(int[] toArray)
    {
        int sum = 0;
        foreach (var item in toArray) sum += item;
        return sum;
    }

    private static int recure(int[] toArray)
    {
        if (toArray.Length == 0) return 0;
        return toArray[0] + recure(toArray.Skip(1).ToArray());
    }
}