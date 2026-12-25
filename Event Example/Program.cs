namespace Event_Example;

class Program
{
   static void Main(string[] args)
    {
        Button buttonObj = new Button();
        using ButtonUI buttonUiObj = new ButtonUI(buttonObj);
        using ClickCounter clickCounter = new ClickCounter(buttonObj);
        buttonObj.Click(3);
    }
}