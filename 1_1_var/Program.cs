using System.Globalization;

namespace _1_1_var;

class Program
{
    // var 를 적절히 사용하자. 
    static void Main(string[] args)
    {
        // 1안
        // TextWriter : 일련의 문자를 순차적으로 작성할수 있는 작성기. 
        var dic = new Dictionary<string, Action<TextWriter>>();
        // Dictionary<string, Action<TextWriter>> dic3 = new Dictionary<string, Action<TextWriter>>();
        dic.Add("sss", _ => Console.WriteLine("sss"));
        dic.Add("ss1", _ => Console.WriteLine("s1s"));

        // 2안
        var dic2 = new Dictionary<string, Action<TextWriter>>()
        {
            { "aaa", textWriter => textWriter.WriteLine("aaa") },
            { "bbb", _ => Console.WriteLine("bbb") },
        };


        // Console.Out : TextWrite instance
        // Console.Writeline() 가 내부적으로 사용하는 출력대상. 
        foreach (var item in dic.Values) item(Console.Out);
    }
}

// 아래 Main으로 진행하려면...
// <StartupObject>_1_1_var.Program2</StartupObject>
class Program2
{
    static void Main(string[] args)
    {
        using (StreamWriter writer = new StreamWriter("output.txt"))
        {
            writer.AutoFlush = true;
            Console.SetOut(writer);
            Console.WriteLine(new string('-', 50)); // 파일 출력
        }

        StreamWriter consoleWriter = new StreamWriter(Console.OpenStandardOutput());
        consoleWriter.AutoFlush = true;
        Console.SetOut(consoleWriter);
        Console.WriteLine(new string('-', 50));
    }
}

class Program3
{
    static void Main(string[] args)
    {
        var actions = new Dictionary<string, Action<int>>()
        {
            { "print", x => { Console.WriteLine($"값 : {x}"); } },
            { "square", x => { Console.WriteLine($"{x}^2 : {x * x}"); } },
            { "double", x => { Console.WriteLine($"{x}*2 : {x * 2}"); } },
        };
        
        // action 실행
        // actions["print"](1);
        // actions["square"](2);
        // actions["double"](3);

        // dictionary에서 key를 찾아서 action 실행. 
        if (actions.TryGetValue("print", out var action)) action(4);
        else Console.WriteLine("errror : key not found");

    }
}