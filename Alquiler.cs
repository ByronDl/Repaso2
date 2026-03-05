using System;

namespace Repaso2
{
    public class Alquiler
    {
        public string NitCliente { get; set; }
        public string PlacaVehiculo { get; set; }
        public DateTime FechaAlquiler { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public int Kilometros { get; set; }
    }
}
