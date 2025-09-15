using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace _2_7_serialization;

class Program
{
    static void Main(string[] args)
    {
        SampleSerializableClass obj = new SampleSerializableClass()
        {
            Address = "aaa",
            Value = "bbb",
            Temp = "ccc", // 직렬화에서 제외
        };
        // obj.Value = "hello";
        // obj.Address = "ddd";

        DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(SampleSerializableClass));

        // stream
        using (Stream stream = new FileStream("sample.json", FileMode.Create))
        {
            serializer.WriteObject(stream, obj);
        }

        // memoryStream - console 출력을 위해 사용. 
        using (var ms = new MemoryStream())
        {
            serializer.WriteObject(ms, obj);
            ms.Position = 0;
            string json = new StreamReader(ms).ReadToEnd();
            Console.WriteLine("콘솔 출력 ---");
            Console.WriteLine(json);

            // stream.Write(Encoding.UTF8.GetBytes(json),0,json.Length);
        }


        using (Stream stream = new FileStream("sample.json", FileMode.Open))
        {
            SampleSerializableClass read = (SampleSerializableClass)serializer.ReadObject(stream);
            Console.WriteLine(read.Value);
        }
    }
}

// dataContract - data serialization 대상, json/xml 직렬화
[DataContract]
class SampleSerializableClass
{
    [DataMember] public string Value { get; set; }
    [DataMember] public string Address { get; set; }
    public string Temp { get; set; }
}