using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_EDD.SOLID
{
    public interface IRepositorioSesion
    {
        List<RegistroSesion> ObtenerSesiones();

        string ObtenerSesion(int idSesion);
        void AgregarSesion(RegistroSesion registro);
        void ActualizaTotalUltimo(double total);

    }
}
