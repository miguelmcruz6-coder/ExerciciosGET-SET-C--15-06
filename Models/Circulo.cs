using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Circulo
    {
        private double raio;
        public double Raio
        {
            get{return raio;}
            set
            {
                if(raio == 0) raio = value;
            }
        }
        public double Diametro
        {
            get{return (raio * 2);}
        }
        public double Area
        {
            get{return (3.14 * (raio * raio));}
        }
    }
}