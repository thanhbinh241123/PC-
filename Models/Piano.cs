using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public class Piano : Instrument
    {
        public int Keys { get; private set; }

        public Piano(string name, int year, int keys) : base(name, year)
        {
            Keys = keys;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing with {Keys} keys.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Piano: {Name}, Year: {Year}, Keys: {Keys}");
        }
    }
}

