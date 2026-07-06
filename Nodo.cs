using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_EDD
{
    internal class Nodo
    {
        private string placa;
        private DateTime fecha;
        private TimeSpan hora;
        private int unidad;
        private double tarifa;
        private int metodopago;
        private double descuento;
        private double tarifatotal;
        private Nodo siguiente;
        public string Placa { get => placa; set => placa = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public TimeSpan Hora { get => hora; set => hora = value; }
        public int Unidad { get => unidad; set => unidad = value; }
        public double Tarifa { get => tarifa; set => tarifa = value; }
        public int Metodopago { get => metodopago; set => metodopago = value; }
        public double Descuento { get => descuento; set => descuento = value; }
        public double Tarifatotal { get => tarifatotal; set => tarifatotal = value; }
        internal Nodo Siguiente { get => siguiente; set => siguiente = value; }
    }
}
