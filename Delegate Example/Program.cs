namespace Delegate_Example;

public delegate void Calculator(int a, int b);

class Program
{
    static void Add(int a, int b)
    {
        Console.WriteLine(a + b);
    }
    
    static void Main(string[] args)
    {
        Calculator calculator = Add;
        calculator(5, 2);
    }
}