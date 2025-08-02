using BaseDatos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Clases
{
    public class aeropuerto
    {
        private int Codigo;
        private string IdentificacionAeropuerto;
        private string Ubicacion;
        private string NumeroDePistas;
        private string CapacidadDePasajeros;
        private string AltitudSobreNivelDelMar;
        private string HorarioDeOperacion;




        public void setIdentificacionAeropuerto(string IdentidicacionAeropuerto)
        {
            this.IdentificacionAeropuerto = IdentidicacionAeropuerto;

        }

        public void setUbicacion(string Ubicacion)
        {
            this.Ubicacion = Ubicacion;

        }

        public void setNumeroDePistas(string NumeroDePistas)
        {
            this.NumeroDePistas = NumeroDePistas;

        }
        public void setCapacidadDePasajeros(String CapacidadDePasajeros)
        {
            this.CapacidadDePasajeros = CapacidadDePasajeros;

        }
        public void setAltitudSobreNivelDelMar(String AltitudSobreNivelDelMar)
        {
            this.AltitudSobreNivelDelMar = AltitudSobreNivelDelMar;

        }

        public void setHorarioDeOperacion(String HorarioDeOperacion)
        {
            this.HorarioDeOperacion = HorarioDeOperacion;

        }

        public int getCodigo()
        {
            return this.Codigo;
        }

        public aeropuerto(int Codigo, string IdentificacionAeropuerto, string Ubicacion, string NumeroDePistas, string CapacidadDePasajeros, string AltitudSobreNivelDelMar, string HorarioDeOperacion)
        {
            int secuencialGenerado = BaseDeDatos.BaseDatosavion.Count() + 1;

            this.Codigo = Codigo;
            this.IdentificacionAeropuerto = IdentificacionAeropuerto;
            this.Ubicacion = Ubicacion;
            this.NumeroDePistas = NumeroDePistas;
            this.CapacidadDePasajeros = CapacidadDePasajeros;
            this.AltitudSobreNivelDelMar = AltitudSobreNivelDelMar;
            this.HorarioDeOperacion = HorarioDeOperacion;

            BaseDeDatos.BaseDatosaeropuerto.Add(this);
        }


        public void imprimir()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("Codigo: " + this.Codigo);
            Console.WriteLine("IdentificacionAeropuerto: " + this.IdentificacionAeropuerto);
            Console.WriteLine("Ubicacion: " + this.Ubicacion);
            Console.WriteLine("NumeroDePistas: " + this.NumeroDePistas);
            Console.WriteLine("CapacidadDePasajeros: " + this.CapacidadDePasajeros);
            Console.WriteLine("AltitudSobreNivelDelMar: " + this.AltitudSobreNivelDelMar);
            Console.WriteLine("HorarioDeOperacion: " + this.HorarioDeOperacion);
            Console.WriteLine("=========================================");
        }
    }
}
