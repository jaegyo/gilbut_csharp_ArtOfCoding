namespace _4_6;

class Program
{
    static Dictionary<int, string> dic = new Dictionary<int, string>();

    static void add(int key, string value)
    {
        // 기존안. 
        // if (dic.ContainsKey(key)) throw new ApplicationException("key is already used");
        
        // Add method를 살펴보면.. 
        // TryInsert 처리를 할때. key값을 비교하는 부분이 있음.
        // 참고 코드 
        // if (entries[i].hashCode == hashCode && EqualityComparer<TKey>.Default.Equals(entries[i].key, key)) {
        //     if (behavior == InsertionBehavior.OverwriteExisting) {
        //         entries[i].value = value;
        //         return true;
        //     }
        //
        //     if (behavior == InsertionBehavior.ThrowOnExisting){
        //         ThrowHelper.ThrowAddingDuplicateWithKeyArgumentException(key);
        //     }
        //
        //     return false;
        // }
        // --- 
        // 이런 부분을 알려면.. ms code를 들여다 봐야 한다. 

        dic.Add(key, value);
    }

    static void Main(string[] args)
    {
        var start = DateTime.Now;
        
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
            dic.Clear();
            foreach (var item in Enumerable.Range(0, 1000000))
            {
                add(item, item.ToString());
            }
        }

        Console.WriteLine(DateTime.Now - start);
        // 1,52
        // 1.47 dic.ContainsKey 제거
        // add에 이미 고유성이 확보됨 
    }
}