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
                if (value > 0)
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
                if (value > 0)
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
                if (value > 0)
                {
                    LadoC = value;
                }
            }
        }
        public double Perimetro 
        { 
            get{return (LadoA + LadoB + LadoC);}
        }

        public void Apresentar()
        {
            Console.WriteLine($"Lado A: {LadoA}\nLado B: {LadoB}\nLado : {LadoC}\nPerimetro: {Perimetro}");
        }
    }
}