using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Produto
    {
        private string _nome = string.Empty;
        private decimal _preco;
        private int _quantidade;

        public string Nome
        {
            get { return _nome; }
            set
            {
                if(_nome == "")
                {
                    _nome = value;
                }
            }
        }
        public decimal Preco
        {
            get { return _preco; }
            set
            {
                if(value > 0)
                {
                    _preco = value;
                }
            }
        }
        public int Quantidade
        {
            get { return _quantidade; }
            set
            {
                if(value > 0)
                {
                    _quantidade = value;
                }
            }
        }

        public void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}\nPreço: R${Preco}\nQuantidade: {Quantidade}");
        }
    }
}