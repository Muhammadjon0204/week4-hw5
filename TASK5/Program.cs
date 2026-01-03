
using TASK5;

PaymentCard payment=new PaymentCard();
payment.Balance=1100;
payment.BalanceCard();

System.Console.WriteLine();
payment.TakeMoney(500);
payment.BalanceCard();

System.Console.WriteLine();
payment.WithCard(200);
payment.WithHandMoney(450.5);
payment.BalanceCard();