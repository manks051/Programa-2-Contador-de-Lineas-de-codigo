using Programa_2_Contador_de_Lineas_de_codigo.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Programa_2_Contador_de_Lineas_de_codigo.Services
{
    internal class ContadorLoc
    {
        private static readonly string[] PalabrasClaveControl = { "if", "for", "while", "switch", "case" };

        public ResultadoConteo ContarLineas(string[] lineas)
        {
            var resultado = new ResultadoConteo();
            if (lineas == null || lineas.Length == 0)
            {
                return resultado;
            }

            ParteCodigo parteActual = null;
            bool enBloqueComentario = false;

            foreach (string lineaOriginal in lineas)
            {
                string linea = lineaOriginal.Trim();

                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                if (enBloqueComentario)
                {
                    if (linea.Contains("*/"))
                    {
                        enBloqueComentario = false;
                    }
                    continue;
                }

                if (linea.StartsWith("/*"))
                {
                    if (!linea.Contains("*/"))
                    {
                        enBloqueComentario = true;
                    }
                    continue;
                }

                if (linea.StartsWith("//"))
                {
                    continue;
                }

                // Según estándar definido: llave sola '{' o '}' no suma LOC
                if (linea == "{" || linea == "}")
                {
                    continue;
                }

                int locLinea = 0;

                if (EsDeclaracionClase(linea, out string nombreClase))
                {
                    locLinea += 1;
                    parteActual = new ParteCodigo(nombreClase, "Clase");
                    resultado.Partes.Add(parteActual);
                }
                else if (EsDeclaracionMetodo(linea))
                {
                    locLinea += 1;
                    if (parteActual != null)
                    {
                        parteActual.CantidadElementos += 1;
                    }
                }

                locLinea += ContarPalabrasClave(linea);
                locLinea += ContarPuntoYComa(linea);

                if (locLinea > 0)
                {
                    resultado.TotalLoc += locLinea;
                    if (parteActual != null)
                    {
                        parteActual.Loc += locLinea;
                    }
                }
            }

            return resultado;
        }

        private bool EsDeclaracionClase(string linea, out string nombreClase)
        {
            nombreClase = "ClaseSinNombre";
            var match = Regex.Match(linea, @"\bclass\s+([A-Za-z_][A-Za-z0-9_]*)");
            if (match.Success)
            {
                nombreClase = match.Groups[1].Value;
                return true;
            }
            return false;
        }

        private bool EsDeclaracionMetodo(string linea)
        {
            if (linea.Contains(";") || linea.StartsWith("if") || linea.StartsWith("for") ||
                linea.StartsWith("while") || linea.StartsWith("switch") || linea.StartsWith("catch") ||
                linea.StartsWith("using") || linea.StartsWith("namespace") || linea.StartsWith("new "))
            {
                return false;
            }

            return Regex.IsMatch(linea, @"\b[A-Za-z_][A-Za-z0-9_<>\[\],\s]*\s+[A-Za-z_][A-Za-z0-9_]*\s*\(");
        }

        private int ContarPalabrasClave(string linea)
        {
            int total = 0;
            foreach (string palabra in PalabrasClaveControl)
            {
                total += Regex.Matches(linea, $@"\b{palabra}\b").Count;
            }
            return total;
        }

        private int ContarPuntoYComa(string linea)
        {
            int contador = 0;
            foreach (char c in linea)
            {
                if (c == ';')
                {
                    contador++;
                }
            }
            return contador;
        }
    }
}
    

