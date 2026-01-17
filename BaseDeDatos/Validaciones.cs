using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaGestion
{
    // ==================== CLASE DE VALIDACIONES ====================
    public static class Validaciones
    {
        public static int LeerEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int resultado) && resultado >= 0)
                {
                    return resultado;
                }
                Console.WriteLine("❌ Error: Debe ingresar un número entero válido (mayor o igual a 0). Ejemplo: 150");
            }
        }

        public static decimal LeerDecimal(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (decimal.TryParse(Console.ReadLine(), out decimal resultado) && resultado >= 0)
                {
                    return resultado;
                }
                Console.WriteLine("❌ Error: Debe ingresar un número decimal válido (mayor o igual a 0). Ejemplo: 1500.50");
            }
        }

        public static DateTime LeerFecha(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime resultado))
                {
                    return resultado;
                }
                Console.WriteLine("❌ Error: Debe ingresar una fecha válida. Ejemplo: 15/03/2020 o 2020-03-15");
            }
        }

        public static bool LeerBooleano(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string respuesta = Console.ReadLine().ToLower();
                if (respuesta == "si" || respuesta == "sí" || respuesta == "s")
                    return true;
                if (respuesta == "no" || respuesta == "n")
                    return false;
                Console.WriteLine("❌ Error: Responda 'sí' o 'no'. Ejemplo: si");
            }
        }

        public static string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(texto))
                {
                    return texto;
                }
                Console.WriteLine("❌ Error: Este campo no puede estar vacío. Ejemplo: Toyota");
            }
        }
    }
}