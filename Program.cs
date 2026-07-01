Account account = new Account()
{
    Balance = 100
};
Account accountSecond = new Account()
{
    Balance = 0
};

account.Withdrow(100);
accountSecond.AddBalance(100);
account.ShowBalance();
accountSecond.ShowBalance();