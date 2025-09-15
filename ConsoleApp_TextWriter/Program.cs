namespace ConsoleApp_TextWriter;

class Program
{
    static void Main(string[] args)
    {
        WriteCharacters();
    }

    private static async void WriteCharacters()
    {
        using StreamWriter writer = File.CreateText("output.txt");
        // WriteLineAsync : 문자열을 텍스트 stream에 비동기적으로 쓴 다음 다음줄 종결자를 쓴다. 
        await writer.WriteLineAsync("ffff");
        await writer.WriteLineAsync("aaa");
    }
}