using System;

namespace TASK4;

public class Counter
{

    public int value;
    
    public Counter()
    {
        value=0;
    }
    public Counter(int startValue)
    {
        value=startValue;
    }
    public void Increase()
    {
        value++;
    }
    public void Increase(int by)
    {
        value+=by;
    }
    public void Decrease()
    {
        value--;
    }
    public void Decrease(int by)
    {
        value-=by;
    }
    public void Print()
    {
        System.Console.WriteLine("Value : "+value);
    }

}
