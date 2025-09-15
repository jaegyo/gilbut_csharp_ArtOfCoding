namespace _1_6_linq;

class Program
{
    static void Main(string[] args)
    {
        int[] array = { 1, -1, 2, -2, 3 };

        // 아래 두 구문은 동일한 결과.
        Console.WriteLine(array.FirstOrDefault(c => c < 0));
        Console.WriteLine(array.Where(c => c < 0).ElementAt(0));


        var index = array
            .Select((value, idx) => new { value, idx })
            .FirstOrDefault(c => c.value < 0)?.idx;
        var item = array
            .Select((value, idx) => new { value, idx })
            .FirstOrDefault(c => c.value < 0);

        Console.WriteLine($"index : {index}");
        Console.WriteLine($"value : {item.value}, index : {item.idx}");
    }
}