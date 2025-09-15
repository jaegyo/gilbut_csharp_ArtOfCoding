namespace _1_7_countDown;

class Program
{
    // 요청사항 
    // 9~0 카운트, 카운트다운 2개 병형. 

    static void Main(string[] args)
    {
        // countDownTaskApp();

        countDownThreadApp();
    }

    private static void countDownThreadApp()
    {
        var thread1 = new Thread(countDown);
        var thread2 = new Thread(countDown);
        var thread3 = new Thread(new ThreadStart(countDown));

        thread1.Start();
        thread2.Start();
        thread3.Start();

        thread1.Join();
        thread2.Join();
        thread3.Join();
    }

    private static void countDownTaskApp()
    {
        var task1 = Task.Run(() => countDownAsync());
        var task2 = Task.Run(() => countDownAsync());

        Task.WaitAll(task1, task2);
    }

    private static void countDown()
    {
        for (int i = 9; i >= 0; i--)
        {
            Console.Write(i);

            // 현재 실행중인 Thread는 cpu을 멈추고 지정시간 동안 대기
            Thread.Sleep(500);
        }

        Console.WriteLine($"\n---Task Done---");
    }


    private static async Task countDownAsync()
    {
        for (int i = 9; i >= 0; i--)
        {
            Console.Write(i);
            await Task.Delay(500);
        }

        Console.WriteLine($"\n---Task Done---");
    }
}