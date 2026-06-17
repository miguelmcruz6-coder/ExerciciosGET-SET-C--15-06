using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Imovel
    {
        public string Endereco
        {
            get { return Endereco; }
            set
            {
                Endereco = value;
            }
        }
        public double Valor
        {
            get { return Valor; }
            set
            {
                Valor = value;
            }
        }
        public double AplicarDesconto(int porcentagem)
        {
            if (porcentagem > 0)
            {
                Valor *= (1 - (porcentagem / 100));
            }
            return Valor;
        }
    }
}