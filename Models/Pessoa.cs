using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Crie uma classe Pessoa com idade. No setIdade, verifique se a pessoa é maior de idade (retorne um booleano ou exiba uma mensagem).

namespace Aula_C__15._06._2026.Models
{
    public class Pessoa
    {
        public int Idade
        {
            get { return Idade; }
            set
            {
                if (Idade == 0 && (Idade > 0 || Idade < 130))
                {
                    Idade = value;
                }
            }
        }
        public bool MaiorIdade
        {
            get
            {
                if (Idade >= 18)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public void Apresentar()
        {
            Console.Write($"Idade: {Idade}\nMaior de idade: ");
            if (MaiorIdade)
            {
                Console.WriteLine("Sim");
            }
            else
            {
                Console.WriteLine("Não");
            }
        }
    }
}