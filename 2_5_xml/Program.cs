using System.Xml;
using System.Xml.Linq;

namespace _2_5_xml;

class Program
{
    static void Main(string[] args)
    {
        //  // 1안
        // var s = "<root><a/><a/><a/></root>";
        // var doc = XDocument.Parse(s);
        // var elements = doc.Descendants("a");
        // Console.WriteLine($"a 요소는 {elements.Count()}");

        // 2안, 3안 공통 
        int? sum = 0;
        var doc = XDocument.Parse("<root><a>11</a><a>2</a></root>");

        // // 2안
        // foreach (var element in doc.Descendants("a"))
        // {
        //     var val = (int?)element;
        //     if (val is not null)
        //     {
        //         Console.WriteLine(val);
        //         sum += val;
        //     }
        // }

        // // 3안
        foreach (var element in doc.Descendants("a"))
        {
            // 무조건 int 타입이라고 생각하는데. error가 발생할수 있음. 

            // 기존안
            // var val = (int?)element;
            // Console.WriteLine(val?.ToString()); // null 이면 출력하지 않고. 
            // sum += val ?? 0;                    // null 이면 0을 더한다.

            // 3-1안
            int val;
            if (int.TryParse(element.Value, out val))
            {
                Console.WriteLine(val);
                sum += val;
            }

            // 3-2안
            if (!string.IsNullOrWhiteSpace(element.Value))
            {
                // ...
            }

            // 3-3안
            var val = string.IsNullOrWhiteSpace(element.Value) ? (int?)null : (int?)int.Parse(element.Value);
            Console.WriteLine(val?.ToString());
            sum += val ?? 0;
        }


        Console.WriteLine($"합계 :{sum}");
    }
}