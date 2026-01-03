using System;

namespace TASK3;

public class Gauge
{

    public int value;

    public Gauge(){}

    public Gauge(int value)
    {
        this.value=value;
    }
    public void Inhance()
    {
        if (value <= 5)
        {
            value++;
        }
        else
        {
            System.Console.WriteLine("Value can not to be more than 5.");
            value=5;
        }
    }
    public void Decrease()
    {
        if (value >= 0)
        {
            value--;
        }
        else
        {
            System.Console.WriteLine("Value can not to be negative");
            value=0;
        }
    }
    public bool Fool()
    {
        if (value == 5)
        {
            return true;
        }
        return false;
    }


}
