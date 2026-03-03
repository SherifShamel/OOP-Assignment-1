using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1.classes
{
    internal class BankAccount
    {
        public string accountHolderName;
        private int accountNumber;
        private decimal balance;
        public int dateOfBirth;

        //public BankAccount(string accountHolderName, int accountNumber, decimal balance)
        //{
        //    this.accountHolderName = accountHolderName;
        //    this.accountNumber = accountNumber;
        //    this.balance = balance;
        //}

        //public decimal getBalance()
        //{
        //    return balance;
        //}
        //public int DateOfBirth { get { return DateTime.Today.Year -  dateOfBirth; } }
        //public decimal Balance
        //{
        //    get { return balance; }
        //    set
        //    {
        //        if (value < 0)
        //        {
        //            Console.WriteLine("Balance cannot be negative.");
        //            return;
        //        }
        //        balance = value;
        //    }
        //}
        //public void withdraw(decimal amount)
        //{
        //    if (amount < 0)
        //    {
        //        Console.WriteLine("Amount cannot be negative.");
        //        return;
        //    }
        //    if (amount > balance)
        //    {
        //        Console.WriteLine("Insufficient funds.");
        //        return;
        //    }
        //    balance -= amount;
        //    Console.WriteLine("Withdrawal Done.");
        //}
    }
}
