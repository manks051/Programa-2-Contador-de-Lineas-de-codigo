using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_2_Contador_de_Lineas_de_codigo.Services
{
    internal class LectorArchivoCodigo
    {
        public string[] LeerLineas(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                return Array.Empty<string>();
            }

            string rutaLimpia = rutaArchivo.Trim().Trim('"', '\'');

            if (!File.Exists(rutaLimpia))
            {
                Console.WriteLine($"El archivo especificado no existe: {rutaLimpia}");
                return Array.Empty<string>();
            }

            return File.ReadAllLines(rutaLimpia);
        }
    }
}
    
