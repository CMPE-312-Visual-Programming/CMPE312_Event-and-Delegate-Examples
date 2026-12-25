namespace Func_Example;

public class Test
{
    public double Add(int a, double b)
    {
        return a + b;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Test t = new Test();
        Func<int, double, double> del = t.Add; 
        double result = del(10, 20.5); 
        Console.WriteLine(result);
    }
}