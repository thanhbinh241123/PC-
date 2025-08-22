using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public class NormalAccount : Account
    {
        public NormalAccount(decimal initialBalance)
        {
            Balance = initialBalance;
        }

        public override void CheckBalance()
        {
            Console.WriteLine($"Your balance: {Balance:N0} đ");
        }
    }
}

