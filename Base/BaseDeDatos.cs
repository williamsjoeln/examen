using BaseDatos.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BaseDatos
{
    public static class BaseDeDatos
    {
        public static List<avion> BaseDatosavion = new List<avion>();
        public static List<aeropuerto> BaseDatosaeropuerto = new List<aeropuerto>();

        public static void ImprimirAvion()
        {
            foreach (var avion in BaseDatosavion)
            {
                avion.imprimir();
            }
        }
        public static void ImprimirAeropuerto()
        {
            foreach (var aeropuerto in BaseDatosaeropuerto)
            {
                aeropuerto.imprimir();
            }
        }
        public static avion BuscarAvionPorId(int id)
        {
            foreach (var avion in BaseDatosavion)
            {
                if (avion.getId() == id)
                {
                    return avion;
                }

            }
            return null;
        }
        public static aeropuerto BuscarAeropuertoPorId(int id)
        {
            foreach (var aeropuerto in BaseDatosaeropuerto)
            {
                if (aeropuerto.getCodigo() == id)
                {
                    return aeropuerto;
                }

            }
            return null;

        }
    }
}
