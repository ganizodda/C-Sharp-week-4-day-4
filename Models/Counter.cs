public class Counter
{
    public int Value {get;set;}
    public void Decrement()
    {
        if(Value > 0)
        {
            Value -= 1;
        }
    }
    public void Increment()
    {
        Value += 1;
    }
}