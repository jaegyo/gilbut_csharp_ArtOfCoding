using System.Runtime.CompilerServices;

namespace _1_17_static;

class Program
{
    static void Main(string[] args)
    {
        // // 기존안 - class instance를 계속 parameter로 전달하는데. class 안에서 직접 처리하는것으로 개선 가능. 
        // var writer = CWC.Create();
        // CWC.Write(writer);
        // CWC.Close(writer);

        // // 2안 개선안
        // var cwc = new CWC();    // instance 생성. 
        // cwc.Create();
        // cwc.Write();
        // cwc.Close();

        // 3안
        try
        {
            using var cwc2 = new CWC();
            cwc2.Create();
            cwc2.Write();
            // cwc2.MakeException();
            cwc2.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}

public class CWC : IDisposable
{
    static TextWriter writer = null;
    bool disposed = false;

    public void Create()
    {
        writer = File.CreateText("a.txt");
    }

    public void Write()
    {
        // 기존안
        // if(writer is not null) writer.WriteLine("Hello World!");

        // ?. 개선안.
        // ?. null check후 method 호출 .. 오호
        writer?.WriteLine("Hello World!2");
    }

    public void MakeException()
    {
        throw new ApplicationException();
    }

    public void Close()
    {
        // if(writer is not null) writer.Close();

        writer?.Close();
    }

    public void Dispose()
    {
        // TODO 관리되는 리소스를 여기에 릴리스
        // this?.Close();  // x. this는 Null 이 아니기에 재귀문제 발생. 

        // if(writer is not null) writer.Close();

        if (!disposed)
        {
            Close();
            disposed = true;
        }

        GC.SuppressFinalize(this);
    }
}