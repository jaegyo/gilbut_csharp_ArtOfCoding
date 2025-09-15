using System.Collections;

namespace _2_1_dictionary;

class Program
{
    static void Main(string[] args)
    {
        // Hashtable 구식 버전 
        // dictionary 제네릭 기반, 타입 안정성. 

        var coll = new Dictionary<object, object>();
        // coll.Add("a","alice");
        Console.WriteLine(coll["a"]);
    }
}