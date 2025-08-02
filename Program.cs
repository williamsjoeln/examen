using BaseDatos.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MostrarMenu();

        }

        public static void MostrarMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================================");
                Console.WriteLine("============= Aviones / aeropuertos==========================");
                Console.WriteLine("====================================================");
                Console.WriteLine("1. Create Avion");
                Console.WriteLine("2. Read Avion");
                Console.WriteLine("3. Read all Aviones");
                Console.WriteLine("4. Update Aviones");
                Console.WriteLine("5. Delete Avion");
                Console.WriteLine("6. Exit");
                Console.WriteLine("7. Create Aeropuerto");
                Console.WriteLine("8. Read Aeropuerto");
                Console.WriteLine("9. Read all Aeropuerto");
                Console.WriteLine("10. Update Aeropuerto");
                Console.WriteLine("11. Delete Aeropuerto");
                Console.WriteLine("12. Exit");
                Console.WriteLine("====================================================");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        createAvion();
                        break;
                    case "2":
                        ReadAvion();
                        break;
                    case "3":
                        ReadAllAviones();
                        break;
                    case "4":
                        UpdateAviones();
                        break;
                    case "5":
                        DeleteAvion();
                        break;
                    case "6":
                        return; // Salir del menú
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Console.ReadLine();
                        break;
                    case "7":
                        createAeropuerto();
                        break;
                    case "8":
                        ReadAeropuerto();
                        break;
                    case "9":
                        ReadAllAeropuerto();
                        break;
                    case "10":
                        UpdateAeropuerto();
                        break;
                    case "11":
                        DeleteAeropuerto();
                        break;
                    case "12":
                        return; // Salir del menú
                    

                }
            }
        }

        private static void DeleteAvion()
        {
            Console.Clear();
            Console.WriteLine("********DELETE AVION**************");
            Console.WriteLine();
            Console.Write("Ingrese el modelo del avion a buscar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            avion objAvionBuscado = BaseDatos.BaseDeDatos.BuscarAvionPorId(id);

            if (objAvionBuscado != null)
            {
               Console.WriteLine($"¿Está seguro de que desea eliminar al Avion: ? (S/N)");
                string confirmacion = Console.ReadLine().ToUpper();
                if (confirmacion == "S")
                {
                    BaseDatos.BaseDeDatos.BaseDatosavion.Remove(objAvionBuscado);
                    Console.WriteLine("avion eliminado con éxito.");
                }
                else
                {
                    Console.WriteLine("Eliminación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("avion no encontrado.");
            }
            Console.ReadLine();
        }

        private static void UpdateAviones()
        {
            Console.Clear();
            Console.WriteLine("********UPDATE AVION**************");
            Console.WriteLine();
            Console.Write("Ingrese la id del avion a buscar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            avion objAvionBuscado = BaseDatos.BaseDeDatos.BuscarAvionPorId(id);

            if (objAvionBuscado != null)
            {
                objAvionBuscado.imprimir();
                Console.Write("Ingrese el modelo del avion a modificar: ");
                string modelo = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese el apellido del avion a modificar: ");
                string CapacidadPasajeros = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese el AnoFabricacion del avion a modificar: ");
                string AnoFabricacion = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese la VelocidadMaxima del avion a modificar: ");
                string VelocidadMaxima = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese la AutonomiaDeVuelo del avion a modificar: ");
                string AutonomiaDeVuelo = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese la EstadoOperativo del avion a modificar: ");
                string EstadoOperativo = Console.ReadLine();
                Console.WriteLine();
                objAvionBuscado.setModelo(modelo); 


                BaseDatos.BaseDeDatos.BaseDatosavion.RemoveAt(objAvionBuscado.getId() - 1); // Eliminar el cliente existente
                BaseDatos.BaseDeDatos.BaseDatosavion.Insert(objAvionBuscado.getId() - 1, objAvionBuscado); // Insertar el cliente actualizado
                Console.WriteLine("avion actualizado con éxito!");
            }
            else
            {
                Console.WriteLine("avion no encontrado.");
            }
            Console.ReadLine();
        }

        private static void ReadAllAviones()
        {
            Console.Clear();
            Console.WriteLine("********READ ALL AVIONES**************");
            Console.WriteLine();
            BaseDatos.BaseDeDatos.ImprimirAvion();
            Console.ReadLine();
        }

        private static void ReadAvion()
        {
            Console.Clear();
            Console.WriteLine("********READ AVION**************");
            Console.WriteLine();
            Console.Write("Ingrese la id del avion a buscar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            avion objAvionBuscado = BaseDatos.BaseDeDatos.BuscarAvionPorId(id);

            if (objAvionBuscado != null)
            {
                objAvionBuscado.imprimir();
            }
            else
            {
                Console.WriteLine("avion no encontrado.");
            }
            Console.ReadLine();
        }

        private static void createAvion()
        {
            Console.Clear();
            Console.WriteLine("********CREAR AVION**************");
            Console.WriteLine();
           
            Console.Write("Ingrese el modelo del avion: ");
            string modelo = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese capacidad del pasajero: ");
            string CapacidadPasajeros = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la AnoFabricacion del avion: ");
            string AnoFabricacion = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la VelocidadMaxima del avion: ");
            string VelocidadMaxima = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la AutonomiaDeVuelo del avion: ");
            string AutonomiaDeVuelo = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la EstadoOperativo del avion: ");
            string EstadoOperativo = Console.ReadLine();
            Console.WriteLine();

            avion objCliente = new avion(modelo, CapacidadPasajeros, AnoFabricacion, VelocidadMaxima, AutonomiaDeVuelo, EstadoOperativo);

            Console.WriteLine($"Avion grabado con éxito!");
            Console.ReadLine();

        }

        private static void DeleteAeropuerto()
        {
            Console.Clear();
            Console.WriteLine("********DELETE AEROPUERTO**************");
            Console.WriteLine();
            Console.Write("Ingrese el modelo del aeropuerto a buscar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            aeropuerto objAeropuertoBuscado = BaseDatos.BaseDeDatos.BuscarAeropuertoPorId(id);

            if (objAeropuertoBuscado != null)
            {
                Console.WriteLine($"¿Está seguro de que desea eliminar al Avion:  ? (S/N)");
                string confirmacion = Console.ReadLine().ToUpper();
                if (confirmacion == "S")
                {
                    BaseDatos.BaseDeDatos.BaseDatosaeropuerto.Remove(objAeropuertoBuscado);
                    Console.WriteLine("aeropuerto eliminado con éxito.");
                }
                else
                {
                    Console.WriteLine("Eliminación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("aeropuerto no encontrado.");
            }
            Console.ReadLine();
        }

        private static void UpdateAeropuerto()
        {
            Console.Clear();
            Console.WriteLine("********UPDATE aeropuerto**************");
            Console.WriteLine();
            Console.Write("Ingrese la id del avion a buscar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            aeropuerto objAeropuertoBuscado = BaseDatos.BaseDeDatos.BuscarAeropuertoPorId(id);

            if (objAeropuertoBuscado != null)
            {
                objAeropuertoBuscado.imprimir();
                Console.Write("Ingrese el modelo del aeropuerto a modificar: ");
                string modelo = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese el apellido del aeropuerto a modificar: ");
                string CapacidadPasajeros = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese el AnoFabricacion del aeropuerto a modificar: ");
                string AnoFabricacion = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese la VelocidadMaxima del aeropuerto a modificar: ");
                string VelocidadMaxima = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese la AutonomiaDeVuelo del aeropuerto a modificar: ");
                string AutonomiaDeVuelo = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Ingrese la EstadoOperativo del aeropuerto a modificar: ");
                string EstadoOperativo = Console.ReadLine();
                Console.WriteLine();
                
                BaseDatos.BaseDeDatos.BaseDatosavion.RemoveAt(objAeropuertoBuscado.getCodigo() - 1); // Eliminar el cliente existente
                BaseDatos.BaseDeDatos.BaseDatosavion.Insert(objAeropuertoBuscado.getCodigo() - 1, objAeropuertoBuscado); // Insertar el cliente actualizado
                Console.WriteLine("avion actualizado con éxito!");
            }
            else
            {
                Console.WriteLine("avion no encontrado.");
            }
            Console.ReadLine();
        }

        private static void ReadAllAeropuerto()
        {
            Console.Clear();
            Console.WriteLine("********READ ALL aeropuerto**************");
            Console.WriteLine();
            BaseDatos.BaseDeDatos.ImprimirAeropuerto();
            Console.ReadLine();
        }

        private static void ReadAeropuerto()
        {
            Console.Clear();
            Console.WriteLine("********READ aeropuerto**************");
            Console.WriteLine();
            Console.Write("Ingrese la id del aeropuerto a buscar: ");
            string id = Console.ReadLine();
            avion objAeropuertoBuscado = BaseDatos.BaseDeDatos.BuscarAeropuertoPorId(id);

            if (objAeropuertoBuscado != null)
            {
                objAeropuertoBuscado.imprimir();
            }
            else
            {
                Console.WriteLine("aeropuerto no encontrado.");
            }
            Console.ReadLine();
        }

        private static void createAeropuerto()
        {
            Console.Clear();
            Console.WriteLine("********CREAR aeropuerto**************");
            Console.WriteLine();
            Console.Write("Ingrese la codigo del avion: ");
            string codigo = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese el identificacion del aeropuerto: ");
            string IdentificacionAeropuerto = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese Ubicacion del pasajero: ");
            string Ubicacion = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la NumeroDePistas del avion: ");
            string NumeroDePistas = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la CapacidadDePasajeros del avion: ");
            string CapacidadDePasajeros = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la AltitudSobreNivelDelMar del avion: ");
            string AltitudSobreNivelDelMar = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese la HorarioDeOperacion del avion: ");
            string HorarioDeOperacion = Console.ReadLine();
            Console.WriteLine();

            aeropuerto objCliente = new aeropuerto(IdentificacionAeropuerto, NumeroDePistas, Ubicacion, AltitudSobreNivelDelMar, CapacidadDePasajeros, HorarioDeOperacion);

            Console.WriteLine($"aeropuerto grabado con éxito!");
            Console.ReadLine();

        }

    }
}
