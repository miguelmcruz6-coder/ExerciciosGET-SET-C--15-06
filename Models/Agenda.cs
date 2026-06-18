using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Agenda
    {
        public class Contato
        {
            public string Nome
            {
                get { return Nome; }
                set
                {
                    if (Nome == "")
                    {
                        Nome = value;
                    }
                }
            }
            public string Telefone
            {
                get { return Telefone; }
                set
                {
                    if (Telefone == "")
                    {
                        Telefone = value;
                    }
                }
            }
            public Contato(string nome, string telefone)
            {
                Nome = nome;
                Telefone = telefone;
            }
        }

        public List<Contato> contatos = new();

        public void AdicionarContato()
        {
            Console.WriteLine("Digite o nome do Contato");
            string nome = Console.ReadLine()!;
            Console.WriteLine("Digite o Telefone do contato");
            string telefone = Console.ReadLine()!;
            if (nome is null || telefone is null)
            {
                Console.WriteLine("Dados Inválido");
            }
            else
            {
                Contato contato = new(nome, telefone);
                Console.WriteLine("Contato criado com sucesso!");
            }
        }
        public void ListarContatos()
        {
            if (contatos.Count > 0)
            {
                foreach (Contato contato in contatos)
                {
                    Console.WriteLine($"Nome: {contato.Nome}\nTelefone: {contato.Telefone}");
                }
            }
            else
            {
                Console.WriteLine("Nenhum contato cadastrado");
            }
        }
    }
}