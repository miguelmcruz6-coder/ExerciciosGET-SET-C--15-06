using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Retangulo
    {
        private double _altura;
        private double _base;

        public double Altura
        {
            get {return _altura;}
            set
            {
                if(value > 0 && value != _base)
                {
                    _altura = value;
                }
            }
        }
        public double Base
        {
            get {return _base;}
            set
            {
                if(value > 0 && value != _altura)
                {
                    _base = value;
                }
            }
        }

        public void CalcularArea()
        {
            Console.Write("Área: ");
            if(_altura > 0 && _base > 0)
            {
                Console.WriteLine((Base * Altura));
            }
            else
            {
                Console.WriteLine("Dados Insuficientes");
            }
        }
        public void Apresentar()
        {
            Console.WriteLine($"Altura: {Altura}\nBase: {Base}");
            CalcularArea();
        }
    }
}