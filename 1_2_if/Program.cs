namespace _1_2_if;

class Program
{
    // switch 보다는 else if() 문으로. 
    // switch 
    // - 가독성 떨어짐. 
    // - 버그 발생. 
    static void Main(string[] args)
    {
        string s = "Red";
        // // 1안
        // convert(ref s);     // ref 
        // Console.WriteLine(s);
        
        // 2안
        convert1(s, out string _out);
        Console.WriteLine(_out);
    }

    private static void convert1(string color, out string colorOut)
    {
        switch (color)
        {
            case "Red":
                colorOut = "빨강";
                break;
            case "Green":
                colorOut = "초록";
                break;
            case "Blue":
                colorOut = "파랑";
                break;
            default:
                colorOut = "알수 억는 색";
                break;
        }
    }

    private static void convert(ref string color)
    {
        switch (color)
        {
            case "Red":
                color = "빨강";
                break;
            case "Green":
                color = "초록";
                break;
            case "Blue":
                color = "파랑";
                break;
            default:
                color = "알수 억는 색";
                break;
        }
    }
}