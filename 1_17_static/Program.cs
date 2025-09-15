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

        // 개선안
        var cwc = new CWC();    // instance 생성. 
        cwc.Create();
        cwc.Write();
        cwc.Close();

    }
}

public class CWC
{
    static TextWriter writer = null;
    public void Create()
    {
       writer = File.CreateText("a.txt");
    }

    public void Write()
    {
        // 기존안
        // if(writer is not null)
        //     writer.WriteLine("Hello World!");
     
        // ?. 개선안.
        // ?. null check후 method 호출 .. 오호
        writer?.WriteLine("Hello World!");
        
    }

    public void Close()
    {
        // if(writer is not null)
        //     writer.Close();
        
        writer?.Close();
    }
}