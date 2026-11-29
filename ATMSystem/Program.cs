using System.Security.Principal;

namespace ATMSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<Account> acc = new List<Account>();

            //pre-defined accounts
            Account acc1 = new Account("James Mark", "100121", "123456", 5670.12m);
            Account acc2 = new Account("Axel Piamonte", "100122", "234567", 15670);
            Account acc3 = new Account("John Paul", "100123", "123456", 6708.87m);
            Account acc4 = new Account("Brent", "100124", "123456", 9345.45m);
            Account acc5 = new Account("b", "100125", "123456", 5645.25m);
            acc.Add(acc1);
            acc.Add(acc2);
            acc.Add(acc3);
            acc.Add(acc4);
            acc.Add(acc5);
            //=====================================================================

            ATM n = new ATM();
            n.setAdmin("admin", "123");
            n.startUp(acc);
        }
    }
}
