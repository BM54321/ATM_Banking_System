using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMSystem
{
    public class Transaction
    {
        private string type;
        private decimal amount;
        private decimal balanceAfter;
        private string? otherParty;
        private DateTime date;

        public Transaction(string type, decimal amount, decimal balanceAfter, string? otherParty = null)
        {
            this.type = type;
            this.amount = amount;
            this.balanceAfter = balanceAfter;
            this.otherParty = otherParty;
            date = DateTime.Now;
        }

        public string getType()
        {
            return type;
        }
        public decimal getAmount()
        {
            return amount;
        }
        public decimal getBalanceAfter()
        {
            return balanceAfter;
        }
        public string? getOtherParty()
        {
            return otherParty;
        }
        public DateTime getDate()
        {
            return date;
        }
    }
}
