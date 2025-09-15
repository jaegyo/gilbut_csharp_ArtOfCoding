using System.Xml;
using System.Xml.Linq;

namespace _2_5_xml;

class Program
{
    static void Main(string[] args)
    {
       var s = "<root><a/><a/><a/></root>";
       var doc = XDocument.Parse(s);
       var elements = doc.Descendants("a");
       Console.WriteLine($"a 요소는 {elements.Count()}");
    }
}
