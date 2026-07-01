public class Account
{
    public double Balance {get;set;}
    public void AddBalance(double amount)
    {
        Balance += amount;
    }
    public void Withdrow(double amount)
    {
        if(Balance > amount)
        {
            Balance -= amount;
        }
        else
        {
            System.Console.WriteLine("Have not money");
        }
    }
    public void ShowBalance()
    {
        System.Console.WriteLine(Balance);
    }
}