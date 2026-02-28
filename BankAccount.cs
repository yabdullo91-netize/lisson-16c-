using System;

namespace lisson_17;

public class BankAccount
{
    public int AccountNumber { get; set;}
    private decimal _balance;
    public string Owner{ get; set;}

    public BankAccount(decimal balance)
    {
        _balance = balance;
    }
    
}
