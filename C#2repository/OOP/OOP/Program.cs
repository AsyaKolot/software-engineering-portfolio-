
class BankAccount
{
    private decimal balance;

    public decimal Balance { get { return balance; } }

    public BankAccount (decimal innitbalance)
    {  
    if (innitbalance >= 0)
        {
           balance = innitbalance;
        }
    }

    public void Deposit (decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
    }

    public bool Withdraw(decimal amount)
    {

        if (balance >= amount && amount > 0)
        {
            balance -= amount;
        }
        else if (balance < amount)
        {
            return true;
        }


        return false ;
    }
}