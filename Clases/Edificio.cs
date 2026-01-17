using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaGestion
{
    // ==================== CLASE EDIFICIO ====================
    public class Edificio
    {
        // Campos privados
        private int IdEdificio;
        private string Nombre;
        private string Direccion;
        private int NumeroPisos;
        private decimal AreaTotal;
        private int Capacidad;
        private DateTime FechaConstruccion;
        private bool TieneAscensor;
        private string TipoEdificio;
        private decimal ValorCatastral;
        private int NumeroEstacionamientos;

        // Propiedades públicas con get público y set privado
        public int idEdificio
        {
            get { return IdEdificio; }
            private set { IdEdificio = value; }
        }

        public string nombre
        {
            get { return Nombre; }
            private set { Nombre = value; }
        }

        public string direccion
        {
            get { return Direccion; }
            private set { Direccion = value; }
        }

        public int numeroPisos
        {
            get { return NumeroPisos; }
            private set { NumeroPisos = value; }
        }

        public decimal areaTotal
        {
            get { return AreaTotal; }
            private set { AreaTotal = value; }
        }

        public int capacidad
        {
            get { return Capacidad; }
            private set { Capacidad = value; }
        }

        public DateTime fechaConstruccion
        {
            get { return FechaConstruccion; }
            private set { FechaConstruccion = value; }
        }

        public bool tieneAscensor
        {
            get { return TieneAscensor; }
            private set { TieneAscensor = value; }
        }

        public string tipoEdificio
        {
            get { return TipoEdificio; }
            private set { TipoEdificio = value; }
        }

        public decimal valorCatastral
        {
            get { return ValorCatastral; }
            private set { ValorCatastral = value; }
        }

        public int numeroEstacionamientos
        {
            get { return NumeroEstacionamientos; }
            private set { NumeroEstacionamientos = value; }
        }

        // Constructor
        public Edificio(int idEdificio, string nombre, string direccion, int numeroPisos,
                        decimal areaTotal, int capacidad, DateTime fechaConstruccion,
                        bool tieneAscensor, string tipoEdificio, decimal valorCatastral,
                        int numeroEstacionamientos)
        {
            this.IdEdificio = idEdificio;
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.NumeroPisos = numeroPisos;
            this.AreaTotal = areaTotal;
            this.Capacidad = capacidad;
            this.FechaConstruccion = fechaConstruccion;
            this.TieneAscensor = tieneAscensor;
            this.TipoEdificio = tipoEdificio;
            this.ValorCatastral = valorCatastral;
            this.NumeroEstacionamientos = numeroEstacionamientos;
        }

        // Métodos adicionales
        public string obtenerTipo()
        {
            return TipoEdificio;
        }

        public override string ToString()
        {
            return $"\n--- EDIFICIO ---\n" +
                   $"ID: {IdEdificio}\n" +
                   $"Nombre: {Nombre}\n" +
                   $"Dirección: {Direccion}\n" +
                   $"Número de Pisos: {NumeroPisos}\n" +
                   $"Área Total: {AreaTotal:N2} m²\n" +
                   $"Capacidad: {Capacidad} personas\n" +
                   $"Fecha de Construcción: {FechaConstruccion:dd/MM/yyyy}\n" +
                   $"Tiene Ascensor: {(TieneAscensor ? "Sí" : "No")}\n" +
                   $"Tipo de Edificio: {TipoEdificio}\n" +
                   $"Valor Catastral: ${ValorCatastral:N2}\n" +
                   $"Número de Estacionamientos: {NumeroEstacionamientos}\n";
        }
    }
}
