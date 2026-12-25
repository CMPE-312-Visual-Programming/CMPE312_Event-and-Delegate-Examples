namespace Event_Example;

public class Button
{
    internal event Action<int>? OnClick;
    
    public void Click(int clickCount)
    {
        OnClick?.Invoke(clickCount);
    }
}

public class ButtonUI:IDisposable
{
    private string[] _array = ["Red", "Green", "Blue", "Yellow"];

    private readonly Button? _button;
    
    public ButtonUI(Button button)
    {
        _button = button;
        _button?.OnClick += UIChange;
    }

    private void UIChange(int clickCount)
    {
        Console.WriteLine($"UI Color is {_array[clickCount%(_array.Length-1)]}");
    }

    public void Dispose()
    {
        Console.WriteLine("Disposed");
        _button?.OnClick -= UIChange;
    }
}

public class ClickCounter:IDisposable
{
    private Button? _button;
    public ClickCounter(Button button)
    {
        _button = button;
        _button?.OnClick += Count;
    }

    private void Count(int count)
    {
        Console.WriteLine($"Click count is {count}");
    }
    
    public void Dispose()
    {
        Console.WriteLine("Disposed");
        _button?.OnClick -= Count;
    }
}