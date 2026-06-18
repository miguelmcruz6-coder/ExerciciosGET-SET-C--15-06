using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Data
    {
        private int _dia;
        private int _mes;
        private int _ano;

        public int Dia
        {
            get { return _dia; }
            set
            {
                if(_dia == 0 && value > 0 && value < 32) _dia = value;
            }
        }
        public int Mes
        {
            get { return _mes; }
            set
            {
                if(_mes == 0 && (value > 0 || value < 13)) _mes = value;
            }
        }
        public int Ano
        {
            get { return _ano; }
            set
            {
                if(_ano == 0 && (value > 0 || value < 2027)) _ano = value;
            }
        }

        public void MostrarData()
        {
            Console.WriteLine($"{Dia}/{Mes}/{Ano}");
        }
    }
}