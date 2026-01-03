using System;

namespace TASK5;

public class PaymentCard
{

private double _balance;
private double _handMoney;
public double Balance
    {
        get
        {
            return _balance;
        }
        set
        {
            _balance=value;
        }
    }
    public void BalanceCard()
    {
        System.Console.WriteLine($"Your balance : {_balance} dollars");
        if (_handMoney > 0)
        {
            System.Console.WriteLine($"You have in your hand : {_handMoney} dollars");
        }
    }
    
    public void ToUp(double amount)
    {
        _balance+=amount;
    }
    public void TakeMoney(double amount)
    {
        if (_balance >= amount)
        {
            System.Console.WriteLine($"You are taked {amount} dollars.");
            _balance-=amount;
            _handMoney=amount;
        }
        else
        {
            System.Console.WriteLine("You have not enough money in your balance.");
        }
    }
    public void WithHandMoney(double amount)
    {
        if (_handMoney >= amount)
        {
            System.Console.WriteLine($"Person can buy with hand money.");
            _handMoney-=amount;
        }
        else
        {
            System.Console.WriteLine("You have not enough money in your hand. May be you can operate with card ???");
        }
    }
    public void WithCard(double amount)
    {
        if (_balance >= amount)
        {
            System.Console.WriteLine($"Person can buy with card.");
            _balance-=amount;
        }
        else
        {
            System.Console.WriteLine("You have not enough money in your balance. May be you can operate with nalichni ???");
        }
    }


}
