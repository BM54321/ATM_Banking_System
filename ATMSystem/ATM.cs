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
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("\n\n" + Pad() + "Login successful!");
                Console.ResetColor();
                Console.ReadKey();
                adminMenu(accounts);
                return;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("\n\n" + Pad() + "Wrong number or PIN");
            Console.ResetColor();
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
                    transactionHistory();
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

    public void transactionHistory()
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

            List<Transaction> list = currentAccount.getHistory();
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

            CenterLine("[0] Back   ⮜Prev[1]   [2]Next➤");
            ChoicePrompt();
            string choice = Console.ReadLine();
            if (choice == "0")
                return;
            if (choice == "1" && page > 0)
                page--;
            if (choice == "2" && page < totalPages - 1)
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
                string choice;
                CenterLine("================================");
                displayAcc(accounts, page);
                CenterLine("================================");
                Console.WriteLine();
                CenterLine("[0] Back   ⮜Prev[1]   [2]Next➤");
                ChoicePrompt();
                choice = Console.ReadLine();
                if (choice == "0")
                    return;
                if (choice == "1" && page > 0)
                    page--;
                if (choice == "2" && page < totalPages - 1)
                    page++;


            }
            catch (Exception)
            {

            }
        }

    }

    public void displayAcc(List<Account> accounts, int page)
    {
        // 10 accounts per page
        for (int i = 0; i < 10; i++)
        {
            int index = page * 10 + i;
            if (index < accounts.Count)
            {
                Console.WriteLine(Pad() + " [{0}] {1}", index + 1, accounts[index].getName());
            }
            else
            {
                Console.WriteLine(Pad() + " [{0}]", index + 1);
            }
        }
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
                    Write("\n" + Pad() + "Account not found", ConsoleColor.Yellow);
                    Console.ReadKey(); continue;
                }
                if(currentAccount.getNumber() == input)
                {
                    Write("\n\n" + Pad() + "Connot transfer to your own account", ConsoleColor.Red);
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
                            Write("\n\n" + Pad() + "Invalid amount", ConsoleColor.Red);
                            Console.ReadKey(); continue;
                        }
                        if (amount > currentAccount.getBalance())
                        {
                            Write("\n\n" + Pad() + "Insuficient balance", ConsoleColor.DarkYellow);
                            Console.ReadKey(); continue;
                        }
                        currentAccount.Transfer(receiver, amount);
                        Write("\n\n" + Pad() + "Transfer success", ConsoleColor.Green);
                        Console.ReadKey(); return;

                    }
                    catch
                    {
                        Write("\n\n" + Pad() + "Invalid input", ConsoleColor.Red);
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
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\n" + Pad() + "Invalid input");
                    Console.ResetColor();
                    Console.ReadKey();
                    continue;
                }
                if (amount <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\n" + Pad() + "Invalid amount");
                    Console.ResetColor(); Console.ReadKey(); continue;
                }
                if (amount > currentAccount.getBalance())
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\n" + Pad() + "Insuficient balance");
                    Console.ResetColor(); Console.ReadKey(); continue;
                }
                currentAccount.Withdraw(amount);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("\n" + Pad() + "Withdraw success");
                Console.ResetColor(); Console.ReadKey(); return;


            }
            catch (Exception)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n" + Pad() + "Invalid input");
                Console.ResetColor();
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
                    Write("\n" + Pad() + "Invalid input", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                if (amount <= 0)
                {
                    Write("\n" + Pad() + "Invalid amount", ConsoleColor.Red);
                    Console.ReadKey();
                    continue;
                }
                currentAccount.Deposit(amount);
                Write("\n" + Pad() + "Deposit success", ConsoleColor.Green);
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
            Console.WriteLine(Pad() + " Name   | " + currentAccount.getName());
            Console.WriteLine(Pad() + " Number | " + currentAccount.getNumber());
            Console.WriteLine(Pad() + " PIN    | " + currentAccount.getPIN());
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
                updateName();
            //UPDATE PIN
            if (choice == "2")
                updatePIN();
            if (choice == "0")
                break;

        }


    }

    public void updateName()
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
                currentAccount.setName(name);
                Write("\n\n" + Pad() + "Name updated successfuly", ConsoleColor.Green);
                Console.ReadKey();
                return;
            }
            else
            {
                Write("\n\n" + Pad() + "Invalid name. Numbers and special characters are not allowed", ConsoleColor.Red);
                Console.ReadKey();
                continue;
            }
        }
    }

    public void updatePIN()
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
            Console.WriteLine("\n" + Pad() + "Enter [Q] to cancel/exit");
            WriteLine("\n" + Pad() + "Enter a 6 digit PIN", ConsoleColor.Gray);
            Console.Write(Pad() + "New PIN :");
            string pin = Console.ReadLine();
            if (pin == "Q" || pin == "q")
            {
                return;
            }
            if (!long.TryParse(pin, out _))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n\n" + Pad() + "Invalid PIN! Numbers only.");
                Console.ResetColor();
            }
            if (pin.Length == 6 && long.TryParse(pin, out _))
            {
                currentAccount.setPIN(pin);
                Write("\n\n" + Pad() + "PIN updated successfuly", ConsoleColor.Green);
                Console.ReadKey();
                return;
            }
            else
            {
                Write("\n\n" + Pad() + "PIN must contain exactly 6 numbers!", ConsoleColor.Red);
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
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\n" + Pad() + "Invalid name. Numbers and special characters are not allowed");
                    Console.ResetColor();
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
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(Pad() + "Invalid PIN! Numbers only.");
                    Console.ResetColor();
                }
                if (pin.Length == 6 && long.TryParse(pin, out _))
                {
                    n.setPIN(pin);
                    n.setNumber(accNum); //Acc Number
                    accounts.Add(n);
                    Console.Write("\n" + Pad() + "Account Number: " + accNum);
                    accountNumber++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("\n\n" + Pad() + "Account created successfuly");
                    Console.ResetColor();
                    Console.Write("\n\n" + Pad() + "Press any key to proceed to login page....");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(Pad() + "PIN must contain exactly 6 numbers!");
                    Console.ResetColor();
                    Console.ReadKey();
                    continue;
                }


            }
            catch (Exception)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(Pad() + "Invalid Input");
                Console.ResetColor();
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