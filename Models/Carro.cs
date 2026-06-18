using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Carro
    {
        private string _marca = string.Empty;
        private string _modelo = string.Empty;
        private int _ano;
        
        public string Marca
        {
            get {return _marca;}
            set
            {
                if(_marca == "")
                {
                    _marca = value;
                }
            }
        }
        public string Modelo
        {
            get {return _modelo;}
            set
            {
                if(_modelo == "")
                {
                    _modelo = value;
                }
            }
        }
        public int Ano
        {
            get {return _ano;}
            set
            {
                if(_ano == 0 && (value > 1886 || value < 2027))
                {
                    _ano = value;
                }
            }
        }

        public void Apresentar()
        {
            Console.WriteLine($"Marca: {Marca}\nModelo: {Modelo}\nAno: {Ano}");
        }
    }
}