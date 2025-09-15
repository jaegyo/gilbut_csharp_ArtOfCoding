namespace _2_2_collections;

class Program
{
    static void Main(string[] args)
    {
        var r = searchItems(n => n >= 2);
        r.ToList().ForEach(i => Console.WriteLine(i));
        // r.RemoveAt(1);  // error 발생. IEnumerable에는 removeAt이 없음. 
        Console.WriteLine($"결과는 {r.Count()}");
    }

    // List - 동적 배열.  add, delete, search, sort
    // ienumerable - 반복할수 있는 시퀀스, foreach문으로 반복가능.
    private static IEnumerable<int> searchItems(Func<int, bool> checkCondition)
    {
        int[] array = { 1, 2, 3 };
        var list = new List<int>();
        foreach (var i in array)
        {
            if (checkCondition(i)) list.Add(i);
        }

        return list;
    }
}