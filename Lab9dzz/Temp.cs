using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab9dzz
{
    public delegate void TemperatureHandler(string message);
    internal class Temp
    {
        public event TemperatureHandler TemperatureTooHigh;
        public void Measure(int value)
        {
            Console.WriteLine($"температура: {value}°C");

            if (value > 100)
            {
                TemperatureTooHigh?.Invoke($"Температура превышена: {value}°C");
            }
        }
    }
}
