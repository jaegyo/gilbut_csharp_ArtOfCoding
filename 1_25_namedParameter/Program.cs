using System.IO.Pipes;

namespace _1_25_namedParameter;

class Program
{
    static void Main(string[] args)
    {
        var tmp = new Person();
        var tmp2 = new Person();
        dumpPersons(tmp, para1: tmp2);
        dumpPersons(para2: tmp);
    }

    private static void dumpPersons(Person para0 = null, Person para1 = null, Person para2 = null)
    {
        Console.WriteLine($"para0 : [{para0}], para1 : [{para1}], para2 : [{para2}]");
    }
}

internal class Person
{
}