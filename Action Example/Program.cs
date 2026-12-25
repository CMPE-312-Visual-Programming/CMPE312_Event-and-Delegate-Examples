namespace Action_Example;

public class Test
{
    public void Display(int a, string b)
    {
        Console.WriteLine($"{a} {b}");
    }
}

class Program
{
    
    static void Main(string[] args)
    {
        Test t = new Test();
        Action<int, string> del = t.Display; 
        del(10, "hello"); 

    }
}