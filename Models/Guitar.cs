using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public class Guitar : Instrument
    {
        public int Strings { get; private set; }

        public Guitar(string name, int year, int strings) : base(name, year)
        {
            Strings = strings;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing with {Strings} strings.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Guitar: {Name}, Year: {Year}, Strings: {Strings}");
        }
    }
}

