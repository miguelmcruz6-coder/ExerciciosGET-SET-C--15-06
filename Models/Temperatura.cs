using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Temperatura
    {
        private decimal _valorEmCelsius;

        public decimal Celsius
        {
            get { return _valorEmCelsius; }
            set
            {
                if (_valorEmCelsius == 0 && value > -273 && value < 100)
                {
                    _valorEmCelsius = value;
                }
            }
        }
        public decimal Fahrenheit
        {
            get
            {
                return ((_valorEmCelsius * 9 / 5) + 32);
            }
        }
    }
}