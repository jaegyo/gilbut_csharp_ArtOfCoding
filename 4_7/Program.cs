namespace _4_7;

class Program
{
    static void Main(string[] args)
    {
        int[] winners = { 2, 1, 5, 3, 5 };
        for (int i = 1; i < winners.Length; i++)
        {
            Console.WriteLine($"등번호 : {i}");
            if(winners.Contains(i))
                Console.WriteLine("우승했기 때문에 상금 백만원 수여");
            else
                Console.WriteLine("상금 x");
            
        }
    }
}