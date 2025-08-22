using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public abstract class Account : IAccount
    {
        public decimal Balance { get; protected set; }

        public abstract void CheckBalance();

        public virtual void BankTransfer(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid transfer amount!");
                return;
            }

            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Your transferred {amount:N0} đ, Your balance: {Balance:N0} đ");
            }
            else
            {
                Console.WriteLine("Not enough balance!");
            }
        }
    }
}
