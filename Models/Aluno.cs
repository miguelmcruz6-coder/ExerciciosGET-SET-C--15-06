using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Aluno
    {
        private string _nome = string.Empty;
        private int _matricula;
        private double _nota;

        public string Nome
        {
            get {return _nome;}
            set
            {
                if(_nome == "")
                {
                    _nome = value;
                }
            }
        }
        public int Matricula
        {
            get {return _matricula;}
            set
            {
                if(_matricula == 0)
                {
                    _matricula = value;
                }
            }
        }
        public double Nota
        {
            get {return _nota;}
            set
            {
                if(value >= 0 && value <= 10)
                {
                    _nota = value;
                }
            }
        }

        public void AdicionarNota()
        {
            Console.WriteLine("Digite a nota");
            Nota = double.Parse(Console.ReadLine()!);
        }

        public void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}\nNota: {Nota}\nMatricula: {Matricula}");
        }
    }
}