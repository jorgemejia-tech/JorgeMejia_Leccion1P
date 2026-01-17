using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaGestion
{
    // ==================== BASE DE DATOS ====================
    public static class BdTPOO
    {
        private static string archivoMotores = "motores.json";
        private static string archivoEdificios = "edificios.json";

        public static List<Motor> motores = new List<Motor>();
        public static List<Edificio> edificios = new List<Edificio>();

        // ==================== MÉTODOS PARA MOTORES ====================
        public static void grabarArchivoMotores()
        {
            string json = JsonSerializer.Serialize(motores, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(archivoMotores, json);
        }

        public static void leerArchivoMotores()
        {
            if (File.Exists(archivoMotores))
            {
                string json = File.ReadAllText(archivoMotores);
                motores = JsonSerializer.Deserialize<List<Motor>>(json);
            }
        }
        
        // ==================== MÉTODOS PARA EDIFICIOS ====================
        public static void grabarArchivoEdificios()
        {
            string json = JsonSerializer.Serialize(edificios, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(archivoEdificios, json);
        }

        public static void leerArchivoEdificios()
        {
            if (File.Exists(archivoEdificios))
            {
                string json = File.ReadAllText(archivoEdificios);
                edificios = JsonSerializer.Deserialize<List<Edificio>>(json);
            }
        }

        // ==================== MÉTODOS GENERALES ====================
        public static void grabarTodosLosArchivos()
        {
            grabarArchivoMotores();
            grabarArchivoEdificios();
        }

        public static void leerTodosLosArchivos()
        {
            leerArchivoMotores();
            leerArchivoEdificios();
        }
    }
}