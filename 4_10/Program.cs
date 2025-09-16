namespace _4_10;

class Program
{
    static void Main(string[] args)
    {
        DateTime start = DateTime.Now;
        int count = 0;
        for (int i = 0; i < 10; i++)
        {
            // 430 files. 1.15
            // foreach (var item in Enumerable
            //              .Range(0, 128)
            //              .Select(c => (char)c)
            //         )
            
            // 20 files. 0.834
            foreach (var item in Enumerable
                         .Range(0, 128)
                         .Select(c => (char)c)
                         .Except(Path.GetInvalidFileNameChars()))   // 무효한 데이터 제외
                                                                    // 무효한 데이터는 처음부터 제외
            {
                // file을 생성하는 데 예외가 발생한다???
                // 예외처리는 무겁다. 
                try
                {
                    File.WriteAllText(item.ToString(), "<UNK>");
                }
                catch (Exception e)
                {
                    count++;
                }
            }
        }

        Console.WriteLine($"Fail to create file {count} files");
        Console.WriteLine(DateTime.Now - start);
    }
}