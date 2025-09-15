namespace dynamic_;

class Program
{
    static void Main(string[] args)
    {
        // dynamic 컴파일시 타입 검사 생략.
        dynamic value = 10;
        value = "hello world";

        Console.WriteLine(value);
    }
}