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
            Account acc1 = new Account("Rex", "100121", "123456", 5670.12m);
            Account acc2 = new Account("Diana", "100122", "234567", 15670);
            Account acc3 = new Account("Keth", "100123", "123456", 6708.87m);
            Account acc4 = new Account("Niff", "100124", "123456", 9345.45m);
            Account acc5 = new Account("Jai", "100125", "123456", 5645.25m);
            Account acc6 = new Account("Rex", "100126", "123456", 5670.12m);
            Account acc7 = new Account("Dian", "100127", "234567", 15670);
            Account acc8 = new Account("Ket", "100128", "123456", 6708.87m);
            Account acc9 = new Account("Nif", "100129", "123456", 9345.45m);
            Account acc10 = new Account("Ja", "100130", "123456", 5645.25m);
            Account acc11 = new Account("Ni", "100131", "123456", 9345.45m);
            Account acc12 = new Account("Jaiq", "100132", "123456", 5645.25m);
            acc.Add(acc1);
            acc.Add(acc2);
            acc.Add(acc3);
            acc.Add(acc4);
            acc.Add(acc5);
            acc.Add(acc6);
            acc.Add(acc7);
            acc.Add(acc8);
            acc.Add(acc9);
            acc.Add(acc10);
            acc.Add(acc11);
            acc.Add(acc12);
            //=====================================================================

            ATM n = new ATM();
            n.setAdmin("admin", "123");
            n.startUp(acc);
        }
    }
}
