using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_EDD.SOLID
{
    public class RepositorioSesion : IRepositorioSesion
    {
        private List<RegistroSesion> _sesiones;
        public RepositorioSesion()
        {
            _sesiones = new List<RegistroSesion>();
        }
        public List<RegistroSesion> ObtenerSesiones()
        {
            return new List<RegistroSesion>(_sesiones);
        }

        public string ObtenerSesion(int id)
        {
            if (id >= 0 && id < _sesiones.Count)
                return _sesiones[id].Usuario;
            return "";
        }
        public void AgregarSesion(RegistroSesion registro)
        {
            _sesiones.Add(registro);
        }
        public void ActualizaTotalUltimo(double total)
        {
            // Validamos que haya al menos una sesión registrada antes de actualizar
            if (_sesiones.Count > 0)
            {
                _sesiones[_sesiones.Count - 1].Total = total;
            }
        }

    }
 }
