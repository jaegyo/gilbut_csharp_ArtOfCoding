
namespace _1_27_password;

class Program
{
    static void Main(string[] args)
    {
        // project code에서 password를 resouce로 분리해서 관리.
        // console project의 경우. resouces가 안보임. 
        string password = _1_27_password.Properties.Resources.Password;
        Console.WriteLine(readFromDatabase(password));
    }

    private static string? readFromDatabase(string password)
    {
        if (password == "ultraman") return "m78";
        return null;
    }
}