using System;

namespace ATMSystem;

public class Account
{
    private string AccountName;
    private string AccountNumber;
    private string PIN;
    private decimal Balance;
    private List<Transaction> history = new List<Transaction>();

    public Account(string name, string number, string pin)
    {
        AccountName = name;
        AccountNumber = number;
        PIN = pin;
        Balance = 0;
    }
    public Account(string name, string number, string pin, decimal balance)
    {
        AccountName = name;
        AccountNumber = number;
        PIN = pin;
        Balance = balance;
    }

    //===========Name===========
    public string getName()
    {
        return AccountName;
    }
    public void setName(string name)
    {
        AccountName = name;
    }

    //===========Number===========
    public string getNumber()
    {
        return AccountNumber;
    }
    public void setNumber(string number)
    {
        AccountNumber = number;
    }

    //===========PIN===========
    public string getPIN()
    {
        return PIN;
    }
    public void setPIN(string pin)
    {
        PIN = pin;
    }

    //===========Balance===========
    public decimal getBalance()
    {
        return Balance;
    }
    public List<Transaction> getHistory()
    {
        return history;
    }
    // sum of all history entries of one type: "Deposit", "Withdraw", "Send" or "Receive"
    public decimal getTotal(string type)
    {
        decimal total = 0;
        foreach (Transaction t in history)
        {
            if (t.getType() == type)
                total += t.getAmount();
        }
        return total;
    }

    // all money this account has ever held: what is left plus everything that went out
    public decimal getAllTimeMoney()
    {
        return Balance + getTotal("Withdraw") + getTotal("Send");
    }
    public void Deposit(decimal amount)
    {
        Balance += amount;
        history.Add(new Transaction("Deposit", amount, Balance));
    }

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
        history.Add(new Transaction("Withdraw", amount, Balance));
    }
    public void Transfer(Account receiver, decimal amount)
    {
        Balance -= amount;
        history.Add(new Transaction("Send", amount, Balance, receiver.getNumber()));
        receiver.Receive(amount, AccountNumber);

    }
    private void Receive(decimal amount, string from)
    {
        Balance += amount;
        history.Add(new Transaction("Receive", amount, Balance, from));
    }

}