using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_C__15._06._2026.Models
{
    public class Voo
    {
        public int NumeroVoo { get; set; }
        public string _origem { get; set; } = "Nenhum";
        public string _destino { get; set; } = "Nenhum";
        public string Origem 
        { 
            get {return _origem;}
            set
            {
                if(value != _destino)
                {
                    _origem = value;
                }
            } 
        }
        public string Destino 
        { 
            get {return _destino;}
            set
            {
                if(value != _origem)
                {
                    _destino = value;
                }
            } 
        }

        public void MostrarVoo()
        {
            Console.WriteLine($"Numero do Voo: {NumeroVoo}\nOrigem: {Origem}\nDestino: {Destino}");
        }
    }
}