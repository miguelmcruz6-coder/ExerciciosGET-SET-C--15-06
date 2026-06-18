using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Paciente
    {
        public string Nome { get; set; } = string.Empty;
        private double _peso { get; set; }
        private double _altura { get; set; }
        public double Peso
        {
            get { return _peso; }
            set
            {
                if (value <= 0)
                {
                    _peso = value;
                }
            }
        }
        public double Altura
        {
            get { return _altura; }
            set
            {
                if (value <= 0)
                {
                    _altura = value;
                }
            }
        }
        public double IMC()
        {
            return (Peso / (Altura * Altura));
        }
    }
}