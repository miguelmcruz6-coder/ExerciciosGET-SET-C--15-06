using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Crie uma classe Funcionario com nome e salario. Use o setSalario para garantir que o salário não seja reajustado para um valor menor. [1, 2]

namespace Aula_C__15._06._2026.Models
{
    public class Funcionario
    {
        private string _nome = string.Empty;
        private double _salario;

        public string Nome
        {
            get { return _nome; }
            set
            {
                if (_nome == "")
                {
                    _nome = value;
                }
            }
        }
        public double Salario
        {
            get { return _salario; }
            set
            {
                if (value > _salario)
                {
                    _salario = value;
                }
            }
        }
        
        public void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}\nSalario: {Salario}");
        }
    }
}