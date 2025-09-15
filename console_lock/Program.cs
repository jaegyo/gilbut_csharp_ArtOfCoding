using System.Globalization;

namespace console_lock;

class Program
{
    static void Main(string[] args)
    {
        // Q. static을 new 하는것이 의미가 있는지?
        // A. Lock을 할때 사용할수도 있음.
        //    잠금 제어 역할만으로 충분
        //    코드는 의미 있지만 잘못된 요령으로 사용
        A a = new A();
    }
}

class A
{
    public static void hello()
    {
        Console.WriteLine("hello world!");
    }
}