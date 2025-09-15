namespace _1_17_static;

class Program
{
    static void Main(string[] args)
    {
        var writer = CWC.Create();
        CWC.Write(writer);
        CWC.Close(writer);
    }
}

internal static class CWC
{
    public static TextWriter Create()
    {
        return File.CreateText("a.txt");
    }

    public static void Write(TextWriter writer)
    {
        writer.WriteLine("Hello World!");
    }

    public static void Close(TextWriter writer)
    {
        writer.Close();
    }
}