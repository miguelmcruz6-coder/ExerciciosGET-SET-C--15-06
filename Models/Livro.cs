using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Livro
    {
        private string _titulo = string.Empty;
        private string _autor = string.Empty;
        private int _numeroPaginas;
        
        public string Titulo
        {
            get { return _titulo; }
            set
            {
                if(_titulo == "")
                {
                    _titulo = value;
                }
            }
        }
        public string Autor
        {
            get { return _autor; }
            set
            {
                if(_autor == "")
                {
                    _autor = value;
                }
            }
        }
        public int NumeroPaginas
        {
            get { return _numeroPaginas; }
            set
            {
                if(_numeroPaginas == 0 && value > 0)
                {
                    _numeroPaginas = value;
                }
            }
        }

        public void Apresentar()
        {
            Console.WriteLine($"Título: {Titulo}\nNumero de Paginas: {NumeroPaginas}\nAutor: {Autor}");
        }
    }
}