using System.Collections;

namespace IEnumerableApp;

class Program
{
    // https://learn.microsoft.com/ko-kr/dotnet/api/System.Collections.Generic.IEnumerable-1?view=net-9.0

    static void Main(string[] args)
    {
        TestStreamREaderEnumerable();
        Console.WriteLine(new string('-', 50));
        TestReadingFile();
    }

    private static void TestStreamREaderEnumerable()
    {
        long memoryBefore = GC.GetTotalMemory(true);
        IEnumerable<string> stringsFound;
        try
        {
            stringsFound = from line in new StreamReaderEnumerable()
                where line.Contains("string to search for")
                select line;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine(@"this example requires a file named");
            return;
        }
    }

    private static void TestReadingFile()
    {
        throw new NotImplementedException();
    }
}

internal class StreamReaderEnumerable : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator()
    {
        throw new NotImplementedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}