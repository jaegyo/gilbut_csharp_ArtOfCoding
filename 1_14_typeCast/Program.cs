namespace _1_14_typeCast;

class Program
{
    static void Main(string[] args)
    {
        int a = 0x48;
        int b = 0x65;
        byte[] array = new byte[8];
        array[0] = (byte)a;
        array[1] = (byte)b;
        array[2] = (byte)0x6c;
        array[3] = (byte)0x6c;

        for (int i = 0; i < array.Length; i++) Console.WriteLine((char)array[i]);

        Console.WriteLine(new string('-', 50));
        char a1 = 'H';
        char b1 = 'e';
        char[] array2 = new char[8];
        array2[0] = a1;
        array2[1] = b1;
        array2[2] = 'l';
        array2[3] = 'l';
        for (int i = 0; i < array2.Length; i++) Console.Write(array2[i]);
    }
}