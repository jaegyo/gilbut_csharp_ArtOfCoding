namespace _4_7;

class Program
{
    static void Main(string[] args)
    {
        int[] winners = { 2, 1, 5, 3, 5, 5, 10 };
        for (int i = winners.Min(); i <= winners.Max(); i++)
        {
            Console.Write($"등번호 : {i}\t");
            if (winners.Contains(i))
                Console.WriteLine($"우승했기 때문에 상금 {winners.Count(c => c == i)}백만원 수여");
            else
                Console.WriteLine("상금 x");
        }
    }
}