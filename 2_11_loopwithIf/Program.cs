namespace _2_11_loopwithIf;

class Program
{
    static void Main(string[] args)
    {
        // 교재 조건이 명확하지 않음. 일본식 문제라 생각
        int[] ar = { 5, 2, -1, 1, 4 };
        // int sum = ar[0]; // sum 에 대한 초기값은 무조건 주네. 
        // for (int i = 1; i < ar.Length; i++)
        // {
        //     if(ar[i] < 0) continue;
        //     sum += ar[i];
        //     Console.WriteLine($"{i} 번째 처리, 현재 합계 {sum}");
        // }
        //
        // Console.WriteLine($"결과 : {sum}");

        // // 기존안
        int[] arWithoutMinus = ar.Where(c => c >= 0).ToArray();
        
        
        // aggregate - 모든 요소를 누적해서 하나의 값으로 만든다. 
        
        // Console.WriteLine($"결과 : {arWithoutMinus.Select((n, i) => new Tuple<int, int>(n, i)).Aggregate((sum, next) => {
        //     var r = sum.Item1 + next.Item1;
        //     Console.WriteLine($"{next.Item2} 번째 처리, 현재 합계 {r}");
        //     return new Tuple<int, int>(r, next.Item2);
        // }).Item1}");

        // // 개선안 - 가독성 
        // var indexed = arWithoutMinus.Select((n, i) => (Value: n, Index: i));
        // var result = indexed.Aggregate(
        //     seed: (Sum: 0, index: -1),
        //     func: (acc, next) =>
        //     {
        //         var currentSum = acc.Sum + next.Value;
        //         Console.WriteLine($"{next.Index} 번째 처리, 현재 합계 {currentSum}");
        //         return (currentSum, next.Index);
        //     });
        
        // Console.WriteLine($"결과 : {result.Sum}");
        //
        
        // // 개선안 - 2
        int sum = 0;
        for (int i = 0; i < arWithoutMinus.Length; i++)
        {
            sum += arWithoutMinus[i];
            Console.WriteLine($"{i}번째 처리, 현재 합계 : {sum}");
        }
        
    }
}