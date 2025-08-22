using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public class ExchangeAccount : Account
    {
        private decimal _exchangeRate;
        private decimal _amount;

        public ExchangeAccount(decimal exchangeRate, decimal amount)
        {
            _exchangeRate = exchangeRate;
            _amount = amount;
            Balance = _exchangeRate * _amount;
        }

        public override void CheckBalance()
        {
            Console.WriteLine($"Your balance: {Balance:N0} đ (Exchange Rate: {_exchangeRate:N0})");
        }
    }
}

