using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Empresa
    {
        private List<Funcionario> funcionarios = new();

        private double FolhaPagamento
        {
            get { return FolhaPagamento; }
            set
            {
                FolhaPagamento = 0;
                foreach (Funcionario funcionario in funcionarios)
                {
                    FolhaPagamento += funcionario.Salario;
                }
            }
        }

        public string AdicionarFuncionario()
        {
            Console.WriteLine("Digite o nome do funcionário");
            string nome = Console.ReadLine()!;
            Console.WriteLine("Digite o salário do funcionário");
            string s = Console.ReadLine()!;
            var nomeExistente = funcionarios.FirstOrDefault(f => f.Nome == nome);
            if (nome is null || nomeExistente is null || s is null)
            {
                return "Falha ao cadastrar funcionário";
            }
            double salario = double.Parse(s);
            Funcionario funcionario = new();
            funcionario.Nome = nome;
            funcionario.Salario = salario;
            return "Funcionário cadastrado com sucesso";
        }
        public void AlterarSalario(string nome, double salario)
        {
            var funcionario = funcionarios.FirstOrDefault(f => f.Nome == nome);
            if (funcionario is not null)
            {
                funcionario.Salario = salario;
            }
        }
        public void MostrarFolha()
        {
            if (funcionarios.Count > 0)
            {
                for (int i = 0; i < funcionarios.Count; i++)
                {
                    Console.WriteLine($"Salário do funcionário {i + 1}: R${funcionarios[i].Salario}");
                }
                FolhaPagamento = 0;
                Console.WriteLine("Total: R$" + FolhaPagamento);
            }

        }
    }
}