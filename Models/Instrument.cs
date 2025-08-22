using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace BankApp.Models
{
    public abstract class Instrument : IInstrument
    {
        public string Name { get; protected set; }
        public int Year { get; protected set; }

        public Instrument(string name, int year)
        {
            Name = name;
            Year = year;
        }

        public abstract void Play();

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Instrument: {Name}, Year: {Year}");
        }
    }
}
