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
        private int numeroPaginas;
        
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
            get { return numeroPaginas; }
            set
            {
                if(numeroPaginas == 0 && value > 0)
                {
                    numeroPaginas = value;
                }
            }
        }
    }
}