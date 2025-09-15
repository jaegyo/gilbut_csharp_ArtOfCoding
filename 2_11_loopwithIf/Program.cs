namespace _2_11_loopwithIf;

class Program
{
    static void Main(string[] args)
    {
        int[] ar = { 5, 2, -1, 1, 4 };
        int sum = ar[0];
        for (int i = 1; i < ar.Length; i++)
        {
            if(ar[i] < 0) continue;
            sum += ar[i];
            Console.WriteLine($"{i} 번째 처리, 현재 합계 {sum}");
        }

        Console.WriteLine($"결과 : {sum}");
    }
}