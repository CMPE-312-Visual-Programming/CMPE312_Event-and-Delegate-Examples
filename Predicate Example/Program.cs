namespace Predicate_Example;

class Program
{
    private static bool IsEven(int number) => number % 2 == 0;
    
    private static bool IsOdd(int number) => number % 2 != 0;
    
    static void Main(string[] args)
    {
        Predicate<int> PredicateRef = IsEven;
        Console.WriteLine(PredicateRef(6));
        Console.WriteLine(PredicateRef(7));
        PredicateRef = IsOdd;
        Console.WriteLine(PredicateRef(6));
        Console.WriteLine(PredicateRef(7));
    }
}