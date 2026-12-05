using Programa_2_Contador_de_Lineas_de_codigo.Models;
using Programa_2_Contador_de_Lineas_de_codigo.Services;
using System;

namespace ContadorLocPSP
{
    class Program
    {
        static void Main(string[] args)
        {
            var lector = new LectorArchivoCodigo();
            var contador = new ContadorLoc();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("================================================");
                Console.WriteLine("   CONTADOR DE LÍNEAS LÓGICAS DE CÓDIGO ");
                Console.WriteLine("================================================");
                Console.WriteLine("1. Analizar archivo de código fuente (.cs)");
                Console.WriteLine("2. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine()?.Trim();

                if (opcion == "2")
                {
                    break;
                }

                if (opcion != "1")
                {
                    Console.WriteLine("\nOpción no válida.");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("\nIngrese la ruta del archivo (.cs): ");
                string ruta = Console.ReadLine();
                string[] lineas = lector.LeerLineas(ruta);

                if (lineas.Length == 0)
                {
                    Console.WriteLine("\nNo hay líneas para analizar.");
                    Console.ReadKey();
                    continue;
                }

                ResultadoConteo resultado = contador.ContarLineas(lineas);

                Console.WriteLine("\n================================================");
                Console.WriteLine("               REPORTE DE CONTEO                ");
                Console.WriteLine("================================================");
                Console.WriteLine($"Total de LOC del archivo: {resultado.TotalLoc}");
                Console.WriteLine("\nDetalle por parte:");

                if (resultado.Partes.Count == 0)
                {
                    Console.WriteLine("  - No se detectaron partes (clases).");
                }
                else
                {
                    foreach (var parte in resultado.Partes)
                    {
                        Console.WriteLine($"  - {parte.Tipo} '{parte.Nombre}': {parte.Loc} LOC | Elementos (métodos): {parte.CantidadElementos}");
                    }
                }

                Console.WriteLine("================================================");
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}