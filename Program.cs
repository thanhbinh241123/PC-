using System;
using System.Collections.Generic;
using BankApp.Models; // Import Models

namespace BankApp
{
    class Program
    {
        static void Main()
        {
            // Question 1: BANK ACCOUNT
            Console.WriteLine("=== BANK ACCOUNT SYSTEM ===");
            Console.Write("Enter initial balance for Normal Account (VND): ");
            decimal normalBalance = decimal.Parse(Console.ReadLine());
            IAccount normalAcc = new NormalAccount(normalBalance);

            normalAcc.CheckBalance();
            normalAcc.BankTransfer(1000000);

            Console.WriteLine("\n--- Exchange Account ---");
            IAccount exchangeAcc = new ExchangeAccount(25000, 1000);
            exchangeAcc.CheckBalance();
            exchangeAcc.BankTransfer(1000000);

            // Question 2: MUSIC STORE
            Console.WriteLine("\n=== MUSIC STORE ===");
            List<IInstrument> instruments = new List<IInstrument>
            {
                new Guitar("Fender Stratocaster", 2022, 6),
                new Guitar("Yamaha C40", 2020, 6),
                new Piano("Yamaha U1", 2021, 88),
                new Piano("Kawai K300", 2023, 88),
                new Guitar("Ibanez RG", 2019, 7)
            };

            foreach (var instrument in instruments)
            {
                instrument.ShowInfo();
                instrument.Play();
            }

            Console.WriteLine("\n=== END OF PROGRAM ===");
        }
    }
}
