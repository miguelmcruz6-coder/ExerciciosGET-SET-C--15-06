using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class ContaBancaria
    {
        private int _numeroConta;
        private decimal _saldo;

        public int NumeroConta
        {
            get { return _numeroConta; }
            set
            {
                if (_numeroConta == 0)
                {
                    _numeroConta = value;
                }
            }
        }

        public void Depositar(decimal valor)
        {
            _saldo += valor;
            Console.Write($"Novo Saldo: {_saldo}");
        }
        public void Sacar(decimal valor)
        {
            if ((_saldo - valor) < 0)
            {
                Console.WriteLine("Saldo Insuficiente!");
            }
            else
            {
                _saldo -= valor;
                Console.Write("Novo ");
            }
            Console.WriteLine($"Saldo: {_saldo}");
        }
        public void MostrarSaldo()
        {
            Console.WriteLine($"Saldo: {_saldo}");
        }
    }
}