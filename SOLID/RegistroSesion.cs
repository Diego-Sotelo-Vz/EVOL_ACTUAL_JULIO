using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_EDD.SOLID
{
    public class RegistroSesion
    {
        public int idSesion { get; set; }
        public string Usuario { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public double Total { get; set; }

        // Constructor completo
        public RegistroSesion(int id, string usuario, DateTime fecha, TimeSpan hora, double total)
        {
            idSesion = id;
            Usuario = usuario;
            Fecha = fecha;
            Hora = hora;
            Total = total;
        }

        // Representación de texto para mostrar en listas
        public override string ToString()
        {
            return $"{Usuario} - {Fecha.ToString()} - {Hora.ToString()} - S/ {Total:F2}";
        }

    }
}
