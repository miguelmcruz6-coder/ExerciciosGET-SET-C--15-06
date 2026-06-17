using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Triangulo
    {
        public double LadoA
        {
            get { return LadoA; }
            set
            {
                if (ValidarLado(value))
                {
                    LadoA = value;
                }
            }
        }
        public double LadoB
        {
            get { return LadoB; }
            set
            {
                if (ValidarLado(value))
                {
                    LadoB = value;
                }
            }
        }
        public double LadoC
        {
            get { return LadoC; }
            set
            {
                if (ValidarLado(value))
                {
                    LadoC = value;
                }
            }
        }
        public bool ValidarLado(double lado)
        {
            if (lado > 0)
            {
                return true;
            }
            return false;
        }
    }
}