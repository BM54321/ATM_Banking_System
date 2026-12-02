using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Metadata.Ecma335;

namespace ATMSystem;

public class ATM
{
    Account currentAccount = null;
    private int accountNumber = 100151;
    private String adminUsername = null;
    private String adminPassword = null;

    public void setAdmin(String usrname, String pass)
    {
        adminUsername = usrname;
        adminPassword = pass;
    }
    public void startUp(List<Account> accounts)
    {
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("MENU");
                Console.ResetColor();
                Console.WriteLine();
                CenterLine("--------------------------------");             
                BlockLine("[1] Login");
                BlockLine("[2] Create Account");
                BlockLine("[3] Admin");
                BlockLine("[0] Exit");
                CenterLine("--------------------------------");
                ChoicePrompt();

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                    loginUser(accounts);
                else if (choice == 2)
                    createUserAccount(accounts);
                else if (choice == 3)
                    loginAdmin(accounts);
                else if (choice == 0)
                    break;

            }
            catch (Exception)
            {
            }
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n");
        CenterLine("==============================================");
        CenterLine("THANK YOU FOR USING ATM BANKING SYSTEM");
        CenterLine("==============================================");
        Console.ResetColor();
        Console.ReadKey();
    }

    public void loginUser(List<Account> accounts)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("LOGIN");
            Console.ResetColor();

            WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
            Console.Write("\n\n" + Pad() + " Username : ");

            string num = Console.ReadLine();

            if (num == "Q" || num == "q")
            {
                return;
            }

            Console.Write("\n" + Pad() + "Enter PIN : ");
            string pin = Console.ReadLine();

            if (pin == "Q" || pin == "q")
            {
                return;
            }

            bool found = false;

            foreach (Account acc in accounts)
            {
                if (acc.getName() == num && acc.getPIN() == pin)
                {
                    currentAccount = acc;
                    found = true;
                    break;
                }
            }

            if (found)
            {
                messageText("Login successful!", ConsoleColor.Green);
                Console.ReadKey();
                userMenu(accounts);
                return;
            }

            messageText("Wrong username or password", ConsoleColor.Red);
            Console.ReadKey();
        }
    }

    public void loginAdmin(List<Account> accounts)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("Admin Login");
            Console.ResetColor();

            WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
            Console.Write("\n\n" + Pad() + "Username : ");
            string username = Console.ReadLine();

            if (username == "Q" || username == "q")
            {
                return;
            }

            Console.Write("\n" + Pad() + "Password : ");
            string pass = Console.ReadLine();

            if (pass == "Q" || pass == "q")
            {
                return;
            }

            if (username == adminUsername && pass == adminPassword)
            {
                messageText("Login successful!", ConsoleColor.Green);
                Console.ReadKey();
                adminMenu(accounts);
                return;
            }

            messageText("Wrong username or password", ConsoleColor.Red);
            Console.ReadKey();
        }
    }

    public void userMenu(List<Account> accounts)
    {
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("USER MENU");
                Console.ResetColor();
                Console.WriteLine("\n" + Pad() + "Wellcome back " + currentAccount.getName() + "!\n");
                CenterLine("--------------------------------");
                BlockLine("[1] Check Balance");
                BlockLine("[2] Deposit");
                BlockLine("[3] Withraw");
                BlockLine("[4] Send");
                BlockLine("[5] Transaction History");
                BlockLine("[6] Profile");
                BlockLine("[0] Logout");
                CenterLine("--------------------------------");
                ChoicePrompt();
                string choice = Console.ReadLine();
                if (choice == "1")
                    checkBalance();
                else if (choice == "2")
                    Deposit();
                else if (choice == "3")
                    Withdraw();
                else if (choice == "4")
                    Send(accounts);
                else if (choice == "5")
                    transactionHistory(currentAccount);
                else if (choice == "6")
                    accountProfile(accounts);
                else if (choice == "0")
                    return;
                else
                    continue;


            }
            catch (Exception)
            {

            }

        }
    }

    public void transactionHistory(Account account)
    {
        int page = 0;
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("TRANSACTION HISTORY");
            Console.ResetColor();
            Console.WriteLine("\n");

            List<Transaction> list = account.getHistory();
            int totalPages = Math.Max(1, (list.Count + 4) / 5);

            if (list.Count == 0)
                Console.WriteLine(Pad() + "No transactions yet\n");

            // 5 per page, newest first
            for (int i = 0; i < 5; i++)
            {
                int index = list.Count - 1 - (page * 5 + i);
                if (index < 0)
                    break;
                Transaction t = list[index];
                bool incoming = t.getType() == "Deposit" || t.getType() == "Receive";

                string label = t.getType();
                if (t.getOtherParty() != null)
                    label += (t.getType() == "Send" ? " to " : " from ") + t.getOtherParty();

                Console.WriteLine(Pad() + t.getDate().ToString("MMM dd, yyyy hh:mm tt"));
                Console.Write(Pad() + label + "  ");
                Write((incoming ? "+" : "-") + "₱" + t.getAmount().ToString("N2"), incoming ? ConsoleColor.Green : ConsoleColor.Red);
                Console.WriteLine();
                Console.WriteLine();
            }

            CenterLine("[0] Back   ⮜Prev[P]   [N]Next➤");
            ChoicePrompt();
            string choice = Console.ReadLine();
            if (choice == "0")
                return;
            if ((choice == "P" || choice == "p") && page > 0)
                page--;
            if ((choice == "N" || choice == "n") && page < totalPages - 1)
                page++;
        }
    }

    public void adminMenu(List<Account> accounts)
    {
        while (true)
        {
            try
            {

                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("ADMIN MENU");
                Console.ResetColor();
                Console.WriteLine("\n");
                BlockLine("[1] Bank Statistic");
                BlockLine("[2] View Users");
                BlockLine("[0] Logout");
                ChoicePrompt();
                string choice = Console.ReadLine();
                if (choice == "0")
                    return;
                if (choice == "1")
                    bankStatistics(accounts);
                if (choice == "2")
                    viewUsers(accounts);
                else
                    continue;

            }
            catch (Exception)
            {
                continue;
            }

        }
    }

    public void viewUsers(List<Account> accounts)
    {

        int page = 0;
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("USERS");
                Console.ResetColor();
                Console.WriteLine();
                Console.Write("\n" + Pad() + "Total users : ");
                WriteLine("" + accounts.Count(), ConsoleColor.Green);
                Console.WriteLine();
                int totalPages = Math.Max(1, (accounts.Count + 9) / 10);
                if (page > totalPages - 1)
                    page = totalPages - 1;
                string choice;
                CenterLine("================================");
                displayAcc(accounts, page);
                CenterLine("================================");
                Console.WriteLine();
                CenterLine("[0] Back   ⮜Prev[P]   [N]Next➤");
                ChoicePrompt();
                choice = Console.ReadLine();
                if (choice == "0")
                    return;
                if ((choice == "P" || choice == "p") && page > 0)
                    page--;
                if ((choice == "N" || choice == "n") && page < totalPages - 1)
                    page++;

                // a number shown on this page opens that user
                int number;
                if (int.TryParse(choice, out number) && number > page * 10 && number <= Math.Min(accounts.Count, page * 10 + 10))
                    userDetails(accounts, accounts[number - 1]);

            }
            catch (Exception)
            {

            }
        }

    }

    public void displayAcc(List<Account> accounts, int page)
    {
        // 10 accounts per page: [no.] name ........ account number (right side)
        for (int i = 0; i < 10; i++)
        {
            int index = page * 10 + i;
            string row = " [" + (index + 1).ToString().PadLeft(2) + "]";
            if (index < accounts.Count)
            {
                string number = accounts[index].getNumber();
                string name = accounts[index].getName();
                int nameWidth = Math.Max(1, BlockWidth - row.Length - number.Length - 2);
                if (name.Length > nameWidth)
                    name = name.Substring(0, nameWidth - 1) + "…";
                Console.WriteLine(Pad() + row + " " + name.PadRight(nameWidth + 1) + number);
            }
            else
            {
                Console.WriteLine(Pad() + row);
            }
        }
    }

    public void userDetails(List<Account> accounts, Account account)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("USER DETAILS");
            Console.ResetColor();
            Console.WriteLine("\n\n" + Pad() + "--------------------------------");
            Console.WriteLine(Pad() + " Name   | " + account.getName());
            Console.WriteLine(Pad() + " Number | " + account.getNumber());
            CenterLine("--------------------------------");
            Console.WriteLine("\n");
            BlockLine("[1] Edit Name");
            BlockLine("[2] Edit PIN");
            BlockLine("[3] Statistics");
            BlockLine("[4] Transaction History");
            BlockLine("[5] Delete Account");
            BlockLine("[0] Back");
            ChoicePrompt();
            string choice = Console.ReadLine();
            if (choice == "1")
                updateName(account);
            else if (choice == "2")
                updatePIN(account);
            else if (choice == "3")
                userStatistics(account);
            else if (choice == "4")
                transactionHistory(account);
            else if (choice == "5")
            {
                if (deleteAccount(accounts, account))
                    return;
            }
            else if (choice == "0")
                return;
        }
    }

    public void userStatistics(Account account)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("USER STATISTIC");
            Console.ResetColor();
            Console.WriteLine("\n\n" + Pad() + "--------------------------------");
            Console.WriteLine(Pad() + " Name           | " + account.getName());
            Console.Write(Pad() + " Balance        | ₱");
            Write(account.getBalance().ToString("N2"), ConsoleColor.Green);
            Console.WriteLine();
            Console.WriteLine(Pad() + " Total deposit  | ₱" + account.getTotal("Deposit").ToString("N2"));
            Console.WriteLine(Pad() + " Total withdraw | ₱" + account.getTotal("Withdraw").ToString("N2"));
            Console.WriteLine(Pad() + " Total sent     | ₱" + account.getTotal("Send").ToString("N2"));
            Console.WriteLine(Pad() + " All-time money | ₱" + account.getAllTimeMoney().ToString("N2"));
            CenterLine("--------------------------------");
            Console.WriteLine("\n\n");
            BlockWrite("◀Back[0]");
            char choice = Char.ToUpper(Console.ReadKey().KeyChar);
            if (choice == '0')
                return;
        }
    }

    public bool deleteAccount(List<Account> accounts, Account account)
    {
        Console.Clear();
        spaceVertical();
        Console.ForegroundColor = ConsoleColor.Cyan;
        CenterLine("================================");
        CenterLine("ATM MACHINE");
        CenterLine("================================");
        CenterLine("DELETE ACCOUNT");
        Console.ResetColor();
        Console.WriteLine("\n\n" + Pad() + "--------------------------------");
        Console.WriteLine(Pad() + " Name   | " + account.getName());
        Console.WriteLine(Pad() + " Number | " + account.getNumber());
        CenterLine("--------------------------------");
        WriteLine("\n" + Pad() + "Delete this account permanently?", ConsoleColor.Red);
        Console.WriteLine();
        BlockLine("[Y] Yes, delete");
        BlockLine("[N] No, cancel");
        ChoicePrompt();
        string choice = Console.ReadLine();
        if (choice == "Y" || choice == "y")
        {
            accounts.Remove(account);
            messageText("Account deleted", ConsoleColor.Green);
            Console.ReadKey();
            return true;
        }
        return false;
    }

    public void Send(List<Account> accounts)
    {
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("SEND");
                Console.ResetColor();
                WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
                Console.Write("\n\n"+Pad()+"Avail Bal : ₱");
                WriteLine(currentAccount.getBalance().ToString("N2"), ConsoleColor.Green);
                Console.Write("\n"+Pad()+"  Number : ");
                string input = Console.ReadLine();
                if (input == "Q" || input == "q")
                    return;
                bool found = false;
                Account receiver = null;
                foreach (Account acc in accounts)
                {
                    if (acc.getNumber() == input)
                    {
                        receiver = acc;
                        found = true;
                        break;
                    }
                }
                if(!found)
                {
                    messageText("Account not found", ConsoleColor.Yellow);
                    Console.ReadKey(); continue;
                }
                if(currentAccount.getNumber() == input)
                {
                    messageText("Connot transfer to your own account", ConsoleColor.Red);
                    Console.ReadKey(); continue;
                }

                while (true)
                {
                    try
                    {
                        Console.Clear();
                        spaceVertical();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        CenterLine("================================");
                        CenterLine("ATM MACHINE");
                        CenterLine("================================");
                        CenterLine("SEND");
                        Console.ResetColor();
                        WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
                        Console.Write("\n\n" + Pad() + "Avail Bal : ₱");
                        WriteLine(currentAccount.getBalance().ToString("N2"), ConsoleColor.Green);
                        Console.WriteLine("\n" + Pad() + "  Number : " + input);
                        Console.WriteLine("\n" + Pad() + "    Name : " + receiver.getName());
                        decimal amount;
                        Console.Write("\n" + Pad() + "  Amount : ₱");
                        amount = Convert.ToDecimal(Console.ReadLine());
                        if (amount.ToString() == "Q" || amount.ToString() == "q")
                            break;
                        if (amount <= 0)
                        {
                            messageText("Invalid amount", ConsoleColor.Red);
                            Console.ReadKey(); continue;
                        }
                        if (amount > currentAccount.getBalance())
                        {
                            messageText("Insuficient balance", ConsoleColor.DarkYellow);
                            Console.ReadKey(); continue;
                        }
                        currentAccount.Transfer(receiver, amount);
                        messageText("Transfer success", ConsoleColor.Green);
                        Console.ReadKey(); return;

                    }
                    catch
                    {
                        messageText("Invalid input", ConsoleColor.Red);
                        Console.ReadKey(); continue;
                    }
                    
                }

            }
            catch (Exception)
            {
               
            }

        }
    }

    public void bankStatistics(List<Account> accounts)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("BANK STATISTIC");
            Console.ResetColor();
            Console.Write("\n\n" + Pad() + "Total users : ");
            WriteLine("" + accounts.Count(), ConsoleColor.Green);
            decimal totalMoney = 0;
            foreach (Account acc in accounts)
            {
                totalMoney += acc.getBalance();
            }
            Console.Write("\n" + Pad() + "Total money : ₱");
            Write("" + totalMoney.ToString("N2"), ConsoleColor.Green);
            Console.Write("\n\n" + Pad() + "Enter [Q] to return ");
            string choice = Console.ReadLine();
            if (choice == "Q" || choice == "q")
                return;
        }
    }

    public void Withdraw()
    {
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("WITHDRAW");
                Console.ResetColor();
                WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
                Console.Write("\n\n" + Pad() + "Avail Bal : ₱");
                WriteLine(currentAccount.getBalance().ToString("N2"), ConsoleColor.Green);
                Console.Write("\n\n" + Pad() + "Ammount : ₱");
                string input = Console.ReadLine();
                if (input == "Q" || input == "q")
                    return;

                decimal amount;
                if (!decimal.TryParse(input, out amount))
                {
                    messageText("Invalid input", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                if (amount <= 0)
                {
                    messageText("Invalid amount", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                if (amount > currentAccount.getBalance())
                {
                    messageText("Insuficient balance", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                currentAccount.Withdraw(amount);
                messageText("Withdraw success", ConsoleColor.Green);
                Console.ReadKey();
                return;


            }
            catch (Exception)
            {
                messageText("Invalid input", ConsoleColor.Red);
                Console.ReadKey();
                continue;
            }

        }
    }

    public void checkBalance()
    {
        while(true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("BALANCE");
            Console.ResetColor();
            Console.Write("\n\n" + Pad() + "Balance : ₱");
            Write(currentAccount.getBalance().ToString("N2"), ConsoleColor.Green);
            Console.WriteLine("\n\n\n\n");
            BlockWrite("◀Back[0]");
            char choice = Char.ToUpper(Console.ReadKey().KeyChar);
            if (choice == '0')
                return;
            else
                continue;
        }
        
            
    }

    public void Deposit()
    {
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("DEPOSIT");
                Console.ResetColor();
                WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
                Console.Write("\n\n" + Pad() + "Ammount : ₱");
                string input = Console.ReadLine();
                if (input == "Q" || input == "q")
                    return;

                decimal amount;
                if (!decimal.TryParse(input, out amount))
                {                   
                    messageText("Invalid input", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                if (amount <= 0)
                {
                    messageText("Invalid amount", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                currentAccount.Deposit(amount);
                messageText("Deposit success", ConsoleColor.Green);
                Console.ReadKey();
                return;

            }
            catch (Exception)
            {
            }

        }
    }

    public void accountProfile(List<Account> accounts)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("PROFILE");
            Console.ResetColor();
            Console.WriteLine("\n\n"+Pad()+"--------------------------------");
            Console.WriteLine(Pad() + " Name           | " + currentAccount.getName());
            Console.WriteLine(Pad() + " Number         | " + currentAccount.getNumber());
            Console.WriteLine(Pad() + " PIN            | " + currentAccount.getPIN());
            Console.Write(Pad() + " Balance        | ₱");
            Write(currentAccount.getBalance().ToString("N2"), ConsoleColor.Green);
            Console.WriteLine();
            Console.WriteLine(Pad() + " Total deposit  | ₱" + currentAccount.getTotal("Deposit").ToString("N2"));
            Console.WriteLine(Pad() + " Total withdraw | ₱" + currentAccount.getTotal("Withdraw").ToString("N2"));
            Console.WriteLine(Pad() + " Total sent     | ₱" + currentAccount.getTotal("Send").ToString("N2"));
            Console.WriteLine(Pad() + " All-time money | ₱" + currentAccount.getAllTimeMoney().ToString("N2"));
            CenterLine("--------------------------------");
            Console.WriteLine("\n\n");
            BlockLine("[1] Change Info");
            BlockLine("[0] Exit");
            ChoicePrompt();
            string choice = Console.ReadLine();
            if (choice == "1")
                updateAcc(accounts);
            if (choice == "0")
                return;
        }


    }

    public void updateAcc(List<Account> accounts)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("PROFILE");
            Console.ResetColor();
            Console.WriteLine("\n" + Pad() + "Upadte Profile");
            BlockLine("[1] Name");
            BlockLine("[2] PIN");
            BlockLine("[0] Exit");
            ChoicePrompt();
            string choice = Console.ReadLine();
            //UPDATE NAME
            if (choice == "1")
                updateName(currentAccount);
            //UPDATE PIN
            if (choice == "2")
                updatePIN(currentAccount);
            if (choice == "0")
                break;

        }


    }

    public void updateName(Account account)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("UPDATE NAME");
            Console.ResetColor();
            WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
            Console.Write("\n\n" + Pad() + "New name : ");
            string name = Console.ReadLine();
            if (name == "Q" || name == "q")
            {
                return;
            }
            if (name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                account.setName(name);
                messageText("Name updated successfuly", ConsoleColor.Green);
                Console.ReadKey();
                return;
            }
            else
            {
                messageText("Invalid name. Numbers and special characters are not allowed", ConsoleColor.Red);
                Console.ReadKey();
                continue;
            }
        }
    }

    public void updatePIN(Account account)
    {
        while (true)
        {
            Console.Clear();
            spaceVertical();
            Console.ForegroundColor = ConsoleColor.Cyan;
            CenterLine("================================");
            CenterLine("ATM MACHINE");
            CenterLine("================================");
            CenterLine("UPDATE PIN");
            Console.ResetColor();
            WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);
            WriteLine("\n" + Pad() + "Enter a 6 digit PIN", ConsoleColor.Gray);
            Console.Write(Pad() + "New PIN : ");
            string pin = Console.ReadLine();
            if (pin == "Q" || pin == "q")
            {
                return;
            }
            if (!long.TryParse(pin, out _))
            {
                messageText("Invalid PIN! Numbers only.", ConsoleColor.Red);
                Console.ReadKey();
                continue;
            }
            if (pin.Length == 6 && long.TryParse(pin, out _))
            {
                account.setPIN(pin);
                messageText("PIN updated successfuly", ConsoleColor.Green);
                Console.ReadKey();
                return;
            }
            else
            {
                messageText("PIN must contain exactly 6 numbers!", ConsoleColor.Red);
                Console.ReadKey();
                continue;
            }
        }

    }

    public void createUserAccount(List<Account> accounts)
    {
        while (true)
        {
            try
            {
                Console.Clear();
                spaceVertical();
                Console.ForegroundColor = ConsoleColor.Cyan;
                CenterLine("================================");
                CenterLine("ATM MACHINE");
                CenterLine("================================");
                CenterLine("Create Account");
                Console.ResetColor();
                WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit", ConsoleColor.DarkGray);

                Account n = new Account(null, null, null);
                string accNum = accountNumber.ToString();

                //Name
                Console.Write("\n\n" + Pad() + "  Name : ");
                string name = Console.ReadLine();
                if (name == "Q" || name == "q")
                {
                    break;
                }
                if (name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    n.setName(name);
                }
                else
                {
                    messageText("Invalid name. Numbers and special characters are not allowed", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }

                //PIN
                Console.Write("\n" + Pad() + "Enter PIN : ");
                string pin = Console.ReadLine();
                if (pin == "Q" || pin == "q")
                {
                    return;
                }
                if (!long.TryParse(pin, out _))
                {
                    messageText("Invalid PIN! Numbers only.", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                if (pin.Length == 6 && long.TryParse(pin, out _))
                {
                    n.setPIN(pin);
                    n.setNumber(accNum); //Acc Number
                    accounts.Add(n);
                    Console.Write("\n" + Pad() + "Account Number: " + accNum);
                    accountNumber++;
                    messageText("Account created successfuly", ConsoleColor.Green);
                    Console.Write("\n\n" + Pad() + "Press any key to proceed to login page....");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    messageText("PIN must contain exactly 6 numbers!", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }


            }
            catch (Exception)
            {
                messageText("Invalid Input", ConsoleColor.Red);
                Console.ReadKey();
                continue;
            }

        }
    }

    // Width of the centered block (matches the "====" banner).
    private const int BlockWidth = 32;

    // Left margin that centers the block in the current console window.
    private string Pad()
    {
        return new string(' ', Math.Max(0, (Console.WindowWidth - BlockWidth) / 2));
    }

    private void BlockLine(string text)
    {
        Console.WriteLine(Pad() + "  " + text);
    }
    private void BlockWrite(string text)
    {
        Console.Write(Pad() + "  " + text);
    }

    // Blank line, then the ➤ prompt in line with the menu items.
    private void ChoicePrompt()
    {
        Console.Write("\n" + Pad() + "  ");
        Write("➤ ", ConsoleColor.Green);
    }

    // Centers menu and heading text in the console window.
    private void CenterLine(string text)
    {
        int leftPadding = Math.Max(0, (Console.WindowWidth - text.Length) / 2);
        Console.WriteLine(new string(' ', leftPadding) + text);
    }
    private void CenterLine(string text, ConsoleColor color)
    {
        int leftPadding = Math.Max(0, (Console.WindowWidth - text.Length) / 2);
        Console.ForegroundColor = color;
        Console.WriteLine(new string(' ', leftPadding) + text);
        Console.ResetColor();
    }

    private void CenterWrite(string text)
    {
        int leftPadding = Math.Max(0, (Console.WindowWidth - text.Length) / 2);
        Console.Write(new string(' ', leftPadding) + text);
    }

    private void CenterWrite(string text, ConsoleColor color)
    {
        int leftPadding = Math.Max(0, (Console.WindowWidth - text.Length) / 2);
        Console.ForegroundColor = color;
        Console.Write(new string(' ', leftPadding) + text);
        Console.ResetColor();
    }

    public void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    public void WriteLine(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
    public void spaceVertical()
    {
        Console.WriteLine("\n\n\n\n\n");
    }

    public void messageText(string text, ConsoleColor color)
    {
        Console.WriteLine("\n");
        CenterLine("--------------------------------");
        Console.ForegroundColor = color;
        CenterLine("" + text);
        Console.ResetColor();
        CenterWrite("--------------------------------");
    }
}