using SistemaGestion;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaGestion
{
    // ==================== PROGRAMA PRINCIPAL ====================
    class Program
    {
        static void Main(string[] args)
        {
            BdTPOO.leerTodosLosArchivos();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║   SISTEMA DE GESTIÓN - MOTOR Y EDIFICIO   ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.WriteLine("\n--- GESTIÓN DE MOTORES ---");
                Console.WriteLine("1. Agregar Motor");
                Console.WriteLine("2. Eliminar Motor");
                Console.WriteLine("3. Consultar Motor (específico)");
                Console.WriteLine("4. Consultar Todos los Motores");
                Console.WriteLine("5. Actualizar Motor");
                Console.WriteLine("\n--- GESTIÓN DE EDIFICIOS ---");
                Console.WriteLine("6. Agregar Edificio");
                Console.WriteLine("7. Eliminar Edificio");
                Console.WriteLine("8. Consultar Edificio (específico)");
                Console.WriteLine("9. Consultar Todos los Edificios");
                Console.WriteLine("10. Actualizar Edificio");
                Console.WriteLine("\n11. Salir");
                Console.WriteLine("\n════════════════════════════════════════");

                int opcion = Validaciones.LeerEntero("\nSeleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        AgregarMotor();
                        break;
                    case 2:
                        EliminarMotor();
                        break;
                    case 3:
                        ConsultarMotor();
                        break;
                    case 4:
                        ConsultarTodosLosMotores();
                        break;
                    case 5:
                        ActualizarMotor();
                        break;
                    case 6:
                        AgregarEdificio();
                        break;
                    case 7:
                        EliminarEdificio();
                        break;
                    case 8:
                        ConsultarEdificio();
                        break;
                    case 9:
                        ConsultarTodosLosEdificios();
                        break;
                    case 10:
                        ActualizarEdificio();
                        break;
                    case 11:
                        continuar = false;
                        Console.WriteLine("\n✅ Guardando datos y saliendo del sistema...");
                        BdTPOO.grabarTodosLosArchivos();
                        break;
                    default:
                        Console.WriteLine("\n❌ Opción no válida. Intente de nuevo.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        // ==================== MÉTODOS PARA MOTORES ====================
        static void AgregarMotor()
        {
            Console.Clear();
            Console.WriteLine("═══ AGREGAR MOTOR ═══\n");

            int id = BdTPOO.motores.Count > 0 ? BdTPOO.motores[BdTPOO.motores.Count - 1].idMotor + 1 : 1;
            string marca = Validaciones.LeerTexto("Marca: ");
            string modelo = Validaciones.LeerTexto("Modelo: ");
            string numeroSerie = Validaciones.LeerTexto("Número de Serie: ");
            int cilindrada = Validaciones.LeerEntero("Cilindrada (cc): ");
            decimal precio = Validaciones.LeerDecimal("Precio ($): ");
            int potencia = Validaciones.LeerEntero("Potencia (HP): ");
            DateTime fechaFabricacion = Validaciones.LeerFecha("Fecha de Fabricación (dd/mm/yyyy): ");
            bool esElectrico = Validaciones.LeerBooleano("¿Es eléctrico? (sí/no): ");
            string tipoCombustible = Validaciones.LeerTexto("Tipo de Combustible: ");
            decimal pesoKg = Validaciones.LeerDecimal("Peso (kg): ");

            Motor motor = new Motor(id, marca, modelo, numeroSerie, cilindrada, precio, potencia,
                                   fechaFabricacion, esElectrico, tipoCombustible, pesoKg);

            BdTPOO.motores.Add(motor);
            BdTPOO.grabarArchivoMotores();
            Console.WriteLine("\n✅ Motor agregado exitosamente con ID: " + motor.idMotor);
        }

        static void EliminarMotor()
        {
            Console.Clear();
            Console.WriteLine("═══ ELIMINAR MOTOR ═══\n");

            if (BdTPOO.motores.Count == 0)
            {
                Console.WriteLine("❌ No hay motores registrados.");
                return;
            }

            int id = Validaciones.LeerEntero("Ingrese el ID del motor a eliminar: ");
            Motor motor = BdTPOO.motores.Find(m => m.idMotor == id);

            if (motor != null)
            {
                BdTPOO.motores.Remove(motor);
                BdTPOO.grabarArchivoMotores();
                Console.WriteLine("\n✅ Motor eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n❌ No se encontró un motor con ese ID.");
            }
        }

        static void ConsultarMotor()
        {
            Console.Clear();
            Console.WriteLine("═══ CONSULTAR MOTOR ═══\n");

            if (BdTPOO.motores.Count == 0)
            {
                Console.WriteLine("❌ No hay motores registrados.");
                return;
            }

            int id = Validaciones.LeerEntero("Ingrese el ID del motor a consultar: ");
            Motor motor = BdTPOO.motores.Find(m => m.idMotor == id);

            if (motor != null)
            {
                Console.WriteLine(motor);
            }
            else
            {
                Console.WriteLine("\n❌ No se encontró un motor con ese ID.");
            }
        }

        static void ConsultarTodosLosMotores()
        {
            Console.Clear();
            Console.WriteLine("═══ TODOS LOS MOTORES ═══\n");

            if (BdTPOO.motores.Count == 0)
            {
                Console.WriteLine("❌ No hay motores registrados.");
                return;
            }

            foreach (Motor motor in BdTPOO.motores)
            {
                Console.WriteLine(motor);
                Console.WriteLine("----------------------------------------");
            }
        }

        static void ActualizarMotor()
        {
            Console.Clear();
            Console.WriteLine("═══ ACTUALIZAR MOTOR ═══\n");

            if (BdTPOO.motores.Count == 0)
            {
                Console.WriteLine("❌ No hay motores registrados.");
                return;
            }

            int id = Validaciones.LeerEntero("Ingrese el ID del motor a actualizar: ");
            Motor motorViejo = BdTPOO.motores.Find(m => m.idMotor == id);

            if (motorViejo != null)
            {
                Console.WriteLine("\nMotor encontrado. Ingrese los nuevos datos:\n");

                string marca = Validaciones.LeerTexto("Marca: ");
                string modelo = Validaciones.LeerTexto("Modelo: ");
                string numeroSerie = Validaciones.LeerTexto("Número de Serie: ");
                int cilindrada = Validaciones.LeerEntero("Cilindrada (cc): ");
                decimal precio = Validaciones.LeerDecimal("Precio ($): ");
                int potencia = Validaciones.LeerEntero("Potencia (HP): ");
                DateTime fechaFabricacion = Validaciones.LeerFecha("Fecha de Fabricación (dd/mm/yyyy): ");
                bool esElectrico = Validaciones.LeerBooleano("¿Es eléctrico? (sí/no): ");
                string tipoCombustible = Validaciones.LeerTexto("Tipo de Combustible: ");
                decimal pesoKg = Validaciones.LeerDecimal("Peso (kg): ");

                Motor motorNuevo = new Motor(id, marca, modelo, numeroSerie, cilindrada, precio, potencia,
                                            fechaFabricacion, esElectrico, tipoCombustible, pesoKg);

                BdTPOO.motores.Remove(motorViejo);
                BdTPOO.motores.Add(motorNuevo);
                BdTPOO.grabarArchivoMotores();
                Console.WriteLine("\n✅ Motor actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n❌ No se encontró un motor con ese ID.");
            }
        }

        // ==================== MÉTODOS PARA EDIFICIOS ====================
        static void AgregarEdificio()
        {
            Console.Clear();
            Console.WriteLine("═══ AGREGAR EDIFICIO ═══\n");

            int id = BdTPOO.edificios.Count > 0 ? BdTPOO.edificios[BdTPOO.edificios.Count - 1].idEdificio + 1 : 1;
            string nombre = Validaciones.LeerTexto("Nombre: ");
            string direccion = Validaciones.LeerTexto("Dirección: ");
            int numeroPisos = Validaciones.LeerEntero("Número de Pisos: ");
            decimal areaTotal = Validaciones.LeerDecimal("Área Total (m²): ");
            int capacidad = Validaciones.LeerEntero("Capacidad (personas): ");
            DateTime fechaConstruccion = Validaciones.LeerFecha("Fecha de Construcción (dd/mm/yyyy): ");
            bool tieneAscensor = Validaciones.LeerBooleano("¿Tiene ascensor? (sí/no): ");
            string tipoEdificio = Validaciones.LeerTexto("Tipo de Edificio (Residencial/Comercial/Industrial): ");
            decimal valorCatastral = Validaciones.LeerDecimal("Valor Catastral ($): ");
            int numeroEstacionamientos = Validaciones.LeerEntero("Número de Estacionamientos: ");

            Edificio edificio = new Edificio(id, nombre, direccion, numeroPisos, areaTotal, capacidad,
                                            fechaConstruccion, tieneAscensor, tipoEdificio, valorCatastral,
                                            numeroEstacionamientos);

            BdTPOO.edificios.Add(edificio);
            BdTPOO.grabarArchivoEdificios();
            Console.WriteLine("\n✅ Edificio agregado exitosamente con ID: " + edificio.idEdificio);
        }

        static void EliminarEdificio()
        {
            Console.Clear();
            Console.WriteLine("═══ ELIMINAR EDIFICIO ═══\n");

            if (BdTPOO.edificios.Count == 0)
            {
                Console.WriteLine("❌ No hay edificios registrados.");
                return;
            }

            int id = Validaciones.LeerEntero("Ingrese el ID del edificio a eliminar: ");
            Edificio edificio = BdTPOO.edificios.Find(e => e.idEdificio == id);

            if (edificio != null)
            {
                BdTPOO.edificios.Remove(edificio);
                BdTPOO.grabarArchivoEdificios();
                Console.WriteLine("\n✅ Edificio eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n❌ No se encontró un edificio con ese ID.");
            }
        }

        static void ConsultarEdificio()
        {
            Console.Clear();
            Console.WriteLine("═══ CONSULTAR EDIFICIO ═══\n");

            if (BdTPOO.edificios.Count == 0)
            {
                Console.WriteLine("❌ No hay edificios registrados.");
                return;
            }

            int id = Validaciones.LeerEntero("Ingrese el ID del edificio a consultar: ");
            Edificio edificio = BdTPOO.edificios.Find(e => e.idEdificio == id);

            if (edificio != null)
            {
                Console.WriteLine(edificio);
            }
            else
            {
                Console.WriteLine("\n❌ No se encontró un edificio con ese ID.");
            }
        }

        static void ConsultarTodosLosEdificios()
        {
            Console.Clear();
            Console.WriteLine("═══ TODOS LOS EDIFICIOS ═══\n");

            if (BdTPOO.edificios.Count == 0)
            {
                Console.WriteLine("❌ No hay edificios registrados.");
                return;
            }

            foreach (Edificio edificio in BdTPOO.edificios)
            {
                Console.WriteLine(edificio);
                Console.WriteLine("----------------------------------------");
            }
        }

        static void ActualizarEdificio()
        {
            Console.Clear();
            Console.WriteLine("═══ ACTUALIZAR EDIFICIO ═══\n");

            if (BdTPOO.edificios.Count == 0)
            {
                Console.WriteLine("❌ No hay edificios registrados.");
                return;
            }

            int id = Validaciones.LeerEntero("Ingrese el ID del edificio a actualizar: ");
            Edificio edificioViejo = BdTPOO.edificios.Find(e => e.idEdificio == id);

            if (edificioViejo != null)
            {
                Console.WriteLine("\nEdificio encontrado. Ingrese los nuevos datos:\n");

                string nombre = Validaciones.LeerTexto("Nombre: ");
                string direccion = Validaciones.LeerTexto("Dirección: ");
                int numeroPisos = Validaciones.LeerEntero("Número de Pisos: ");
                decimal areaTotal = Validaciones.LeerDecimal("Área Total (m²): ");
                int capacidad = Validaciones.LeerEntero("Capacidad (personas): ");
                DateTime fechaConstruccion = Validaciones.LeerFecha("Fecha de Construcción (dd/mm/yyyy): ");
                bool tieneAscensor = Validaciones.LeerBooleano("¿Tiene ascensor? (sí/no): ");
                string tipoEdificio = Validaciones.LeerTexto("Tipo de Edificio (Residencial/Comercial/Industrial): ");
                decimal valorCatastral = Validaciones.LeerDecimal("Valor Catastral ($): ");
                int numeroEstacionamientos = Validaciones.LeerEntero("Número de Estacionamientos: ");

                Edificio edificioNuevo = new Edificio(id, nombre, direccion, numeroPisos, areaTotal, capacidad,
                                                     fechaConstruccion, tieneAscensor, tipoEdificio, valorCatastral,
                                                     numeroEstacionamientos);

                BdTPOO.edificios.Remove(edificioViejo);
                BdTPOO.edificios.Add(edificioNuevo);
                BdTPOO.grabarArchivoEdificios();
                Console.WriteLine("\n✅ Edificio actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n❌ No se encontró un edificio con ese ID.");
            }
        }
    }
}
