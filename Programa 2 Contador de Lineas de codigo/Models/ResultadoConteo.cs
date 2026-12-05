using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_2_Contador_de_Lineas_de_codigo.Models
{
    internal class ResultadoConteo
    {
        public int TotalLoc { get; set; }
        public List<ParteCodigo> Partes { get; set; }

        public ResultadoConteo()
        {
            TotalLoc = 0;
            Partes = new List<ParteCodigo>();
        }
    }
}
    
