using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_2_Contador_de_Lineas_de_codigo.Models
{
    internal class ParteCodigo
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public int Loc { get; set; }
        public int CantidadElementos { get; set; }

        public ParteCodigo(string nombre, string tipo)
        {
            Nombre = nombre;
            Tipo = tipo;
            Loc = 0;
            CantidadElementos = 0;
        }
    }
}
    
