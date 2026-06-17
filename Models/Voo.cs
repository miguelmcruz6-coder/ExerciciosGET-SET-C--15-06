using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Voo
    {
        public int NumeroVoo { get; set; }
        public string _origim { get; set; } = string.Empty;
        public string _destino { get; set; } = string.Empty;
        public string Origim 
        { 
            get {return _origim;}
            set
            {
                if(value != _destino)
                {
                    _origim = value;
                }
            } 
        }
        public string Destino 
        { 
            get {return _destino;}
            set
            {
                if(value != _origim)
                {
                    _destino = value;
                }
            } 
        }
    }
}