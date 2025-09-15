namespace _1_22_enum;

class Program
{
    static void Main(string[] args)
    {
        report(Age.adult, Sex.male);
    }

    private static void report(Age age, Sex sex)
    {
        switch (age)
        {
            case Age.child:
                Console.WriteLine("Child");
                break;
            case Age.adult:
                Console.WriteLine("Adult");
                
                break;
        }
        switch (sex)
        {
            case Sex.male:
                Console.WriteLine("Male");
                break;
            case Sex.female:
                Console.WriteLine("Female");
                break;
        }

    }
}

enum Sex
{
    male,
    female,
}

enum Age
{
    child,
    adult,
}

