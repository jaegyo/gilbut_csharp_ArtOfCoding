namespace _1_3_for;

class Program
{
    // for
    // foreach 순차접근. 
    
    // for 특정 조건이 성립할 때까지 반복, 순차적으로 접근
    //     컬렉션의 경우. 마지막 데이터를 가져올때 시간이 오래 걸린다.
    //     - index 를 하나씩 증가
    //     - index 를 이용해서 해당요소를 가지고 온다. 
    // foreach 특정 열거 enumerable  interface가 열거된 요소를 하나씩 가지고 온다.
    //     마지막 이라는 개념은 없고. nextTo()
    //     - 컬렉션은 임의 접근 가능. 
    //     - 다음 데이터 주세요. 
    // 따라서.
    // 임의접근이 불가능한 컬렉션의 경우, foreach 구문 사용. 
    
    
    static void Main(string[] args)
    {
        // range() 정수 시퀸스 발생
        // where 각 요소를 조건에 따라 filtering
        // return truen : 모든 요소를 통과
        var heavyQuery = Enumerable.Range(0, 5)
            .Where(c =>
            {
                // 비동기 지연 delay.
                // Task type return
                // Wait() ; Task가 완료될때까지 현재 Thread block
                //     UI thread에서 사용하면 응답이 멈출수 있음. 
                //     서버, 비동기 환경에서는 Deadlock
                // 대안으로는 await
                Task.Delay(500).Wait(); // 무거운 업무를 가상.
                return true;
            });
        
        // 1안과 2안 간의 10배 정도 차이남.
        // foreach구문을 믿고 쓰자. 
        
        var start = DateTime.Now;
        
        // 1안 - 22.977
        // ElementAt 시퀀스에서 지정된 index의 요소를 반환.
        for(int i = 0; i < heavyQuery.Count(); i++) Console.Write(heavyQuery.ElementAt(i));
        Console.WriteLine($"\n소요시간 :{DateTime.Now - start}");
        Console.WriteLine();
     
        // 1-1안
        start = DateTime.Now;
        var enumerator = heavyQuery.GetEnumerator();
        for (;enumerator.MoveNext();) Console.Write(enumerator.Current);
        Console.WriteLine($"소요시간 : {DateTime.Now - start}");
        Console.WriteLine();
        
        // 2안 = 2.556
        // IEnumerable
        start = DateTime.Now;
        heavyQuery.ToList().ForEach(i => Console.Write(i));
        Console.WriteLine($"\n소요시간 :{DateTime.Now - start}");
    }
}

class Program2
{
    static void Main(string[] args)
    {
        var heavyQuery = Enumerable.Range(0, 5).Where(c =>
        {
            Task.Delay(500).Wait();
            return true;
        });
        var start = DateTime.Now;
        var enumerator = heavyQuery.GetEnumerator();
        for (;enumerator.MoveNext();) Console.Write(enumerator.Current);
        Console.WriteLine($"소요시간 : {DateTime.Now - start}");
    }
}