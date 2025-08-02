using BaseDatos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Clases
{
    public class avion
    {
        private int id;
        private string Modelo;
        private string CapacidadPasajeros;
        private string AnoFabricacion;
        private string VelocidadMaxima;
        private string AutonomiaDeVuelo;
        private string EstadoOperativo;




        public void setModelo(string Modelo)
        {
            this.Modelo = Modelo;
            
        }
        public void setCapacidadPasajeros(string CapacidadPasajeros)
        {
            this.CapacidadPasajeros = CapacidadPasajeros;
            
        }

        public void setAnoFabricacion(string AnoFabricacion)
        {
            this.AnoFabricacion = AnoFabricacion;

        }
        public void setVelocidadMaxima(String VelocidadMaxima)
        {
            this.VelocidadMaxima = VelocidadMaxima;

        }
        public void setAutonomiaDeVuelo(String AutonomiaDeVuelo)
        {
            this.AutonomiaDeVuelo = AutonomiaDeVuelo;

        }

        public void setEstadoOperativo(String EstadoOperativo)
        {
            this.EstadoOperativo = EstadoOperativo;

        }

        public int getId()
        {
            return this.id;
        }

        public avion(string Modelo, string CapacidadPasajeros, string AnoFabricacion, string VelocidadMaxima, string AutonomiaDeVuelo, string EstadoOperativo)
        {
            int secuencialGenerado = BaseDeDatos.BaseDatosavion.Count() + 1;

            this.id = secuencialGenerado;
            this.Modelo = Modelo;
            this.CapacidadPasajeros = CapacidadPasajeros;
            this.AnoFabricacion = AnoFabricacion;
            this.VelocidadMaxima = VelocidadMaxima;
            this.AutonomiaDeVuelo = AutonomiaDeVuelo;
            this.EstadoOperativo = EstadoOperativo;

            BaseDeDatos.BaseDatosavion.Add(this);
        }

        public void imprimir()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("ID: " + this.id);
            Console.WriteLine("Modelo: " + this.Modelo);
            Console.WriteLine("CapacidadPasajeros: " + this.CapacidadPasajeros);
            Console.WriteLine("AnoFabricacion: " + this.AnoFabricacion);
            Console.WriteLine("VelocidadMaxima: " + this.VelocidadMaxima);
            Console.WriteLine("AutonomiaDeVuelo: " + this.AutonomiaDeVuelo);
            Console.WriteLine("EstadoOperativo: " + this.EstadoOperativo);
            Console.WriteLine("=========================================");
        }
    }
}
