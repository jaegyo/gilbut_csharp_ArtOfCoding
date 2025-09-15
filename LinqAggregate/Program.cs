namespace LinqAggregate;

class Program
{
    static void Main(string[] args)
    {
        // // 기본 구조. 
        // var result = collection.Aggregate((accumulator, current) =>
        // {
        //     return newValue;
        // });


        int[] numbers = { 1, 2, 3, 4, 5 };
        int sum = numbers.Aggregate((accumulator, current) => accumulator + current);
        Console.WriteLine(sum);

        string[] words = { "one", "two", "three", "four", "five", "six" };
        string sentence = words.Aggregate((accumulator, current) => accumulator + current);
        Console.WriteLine(sentence);

        // 초기값 지정
        int[] numbers1 = { 1, 2, 3, 4, 5 };
        int sum1 = numbers1.Aggregate(10, (accumulator, current) => accumulator + current);
        Console.WriteLine(sum1);

        // 누적 과정에서 로그 찍기
        int[] numbers2 = { 1, 2, 3, 4, 5 };
        int sum2 = numbers1.Aggregate(0, (accumulator, current) =>
        {
            int result = accumulator + current;
            Console.WriteLine($"현재 accumulator : {accumulator}, current : {current}, result : {result} ");
            return result;
        });
        Console.WriteLine(sum1);
    }
}