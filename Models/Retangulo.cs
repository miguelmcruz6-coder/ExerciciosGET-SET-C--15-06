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
                if(value > 0)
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
                if(value > 0)
                {
                    _base = value;
                }
            }
        }

        public void calcularArea()
        {
            if(_altura > 0 && _base > 0)
            {
                Console.WriteLine($"Área: {_base * _altura}");
            }
            else
            {
                Console.WriteLine("Dados Insuficientes");
            }
        }
    }
}