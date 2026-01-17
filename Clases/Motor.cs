using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaGestion
{
    // ==================== CLASE MOTOR ====================
    public class Motor
    {
        // Campos privados
        private int IdMotor;
        private string Marca;
        private string Modelo;
        private string NumeroSerie;
        private int Cilindrada;
        private decimal Precio;
        private int Potencia;
        private DateTime FechaFabricacion;
        private bool EsElectrico;
        private string TipoCombustible;
        private decimal PesoKg;

        // Propiedades públicas con get público y set privado
        public int idMotor
        {
            get { return IdMotor; }
            private set { IdMotor = value; }
        }

        public string marca
        {
            get { return Marca; }
            private set { Marca = value; }
        }

        public string modelo
        {
            get { return Modelo; }
            private set { Modelo = value; }
        }

        public string numeroSerie
        {
            get { return NumeroSerie; }
            private set { NumeroSerie = value; }
        }

        public int cilindrada
        {
            get { return Cilindrada; }
            private set { Cilindrada = value; }
        }

        public decimal precio
        {
            get { return Precio; }
            private set { Precio = value; }
        }

        public int potencia
        {
            get { return Potencia; }
            private set { Potencia = value; }
        }

        public DateTime fechaFabricacion
        {
            get { return FechaFabricacion; }
            private set { FechaFabricacion = value; }
        }

        public bool esElectrico
        {
            get { return EsElectrico; }
            private set { EsElectrico = value; }
        }

        public string tipoCombustible
        {
            get { return TipoCombustible; }
            private set { TipoCombustible = value; }
        }

        public decimal pesoKg
        {
            get { return PesoKg; }
            private set { PesoKg = value; }
        }

        // Constructor
        public Motor(int idMotor, string marca, string modelo, string numeroSerie, int cilindrada,
                     decimal precio, int potencia, DateTime fechaFabricacion, bool esElectrico,
                     string tipoCombustible, decimal pesoKg)
        {
            this.IdMotor = idMotor;
            this.Marca = marca;
            this.Modelo = modelo;
            this.NumeroSerie = numeroSerie;
            this.Cilindrada = cilindrada;
            this.Precio = precio;
            this.Potencia = potencia;
            this.FechaFabricacion = fechaFabricacion;
            this.EsElectrico = esElectrico;
            this.TipoCombustible = tipoCombustible;
            this.PesoKg = pesoKg;
        }

        // Métodos adicionales
        public string obtenerInformacionBasica()
        {
            return $"{Marca} {Modelo} - {Cilindrada}cc";
        }

        public override string ToString()
        {
            return $"\n--- MOTOR ---\n" +
                   $"ID: {IdMotor}\n" +
                   $"Marca: {Marca}\n" +
                   $"Modelo: {Modelo}\n" +
                   $"Número de Serie: {NumeroSerie}\n" +
                   $"Cilindrada: {Cilindrada} cc\n" +
                   $"Precio: ${Precio:N2}\n" +
                   $"Potencia: {Potencia} HP\n" +
                   $"Fecha de Fabricación: {FechaFabricacion:dd/MM/yyyy}\n" +
                   $"Es Eléctrico: {(EsElectrico ? "Sí" : "No")}\n" +
                   $"Tipo de Combustible: {TipoCombustible}\n" +
                   $"Peso: {PesoKg} kg\n";
        }
    }
}