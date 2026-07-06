// ============================================================
// PRINCIPIO: I — Segregación de Interfaces (ISP)
// ARCHIVO:   ISP_InterfacesLista.cs
//
// PROBLEMA ORIGINAL:
//   ListaDoblementeEnlazada tenía TODOS sus métodos en una sola
//   clase sin interfaz:
//       Listar(), desplegar(), eliminar(), Limpiar(),
//       Buscar(), Reportar(), CalcularSumaTotalTarifas()
//
//   Si en el futuro hubiera otro tipo de almacenamiento (ej. una base
//   de datos o una lista simple de solo lectura), esa clase estaría
//   obligada a implementar TODOS los métodos aunque no los necesite.
//   Eso es una "fat interface" → viola ISP.
//
// SOLUCIÓN:
//   Dividir en interfaces pequeñas y específicas.
//   Cada parte del sistema solo depende de la interfaz que usa.
//
//   Form_Sistema usa:   IRegistroPeaje + IBusquedaPeaje
//   btnCuentadia usa:   ICalculoPeaje
//   Un reporte externo podría usar solo: IBusquedaPeaje
// ============================================================

using System.Collections.Generic;

namespace Proyecto_EDD.SOLID
{
    // ── INTERFAZ 1: Operaciones de registro (CRUD) ────────────────────
    // Solo la usa quien necesita agregar, eliminar y limpiar registros.
    public interface IRegistroPeaje
    {
        void AgregarRegistro(RegistroPeaje registro);
        void EliminarPorPlaca(string placa);
        void LimpiarTodos();
        List<RegistroPeaje> ObtenerTodos();
    }

    // ── INTERFAZ 2: Búsqueda ─────────────────────────────────────────
    // Solo la usa quien necesita buscar. Podría implementarla
    // una clase de solo lectura sin capacidad de escribir.
    public interface IBusquedaPeaje
    {
        bool ExistePlaca(string placa);
        RegistroPeaje BuscarPorPlaca(string placa);
    }

    // ── INTERFAZ 3: Cálculos financieros ─────────────────────────────
    // Solo la usa el botón "Cuenta del día" (btnCuentadia).
    // Una clase de reporte podría implementar solo esta interfaz
    // sin saber nada de cómo se agregan o eliminan registros.
    public interface ICalculoPeaje
    {
        double CalcularSumaTotal();
        int ContarVehiculos();
    }

    // ── IMPLEMENTACIÓN COMPLETA ───────────────────────────────────────
    // La ListaDoblementeEnlazada implementa las tres interfaces
    // porque necesita hacer todo. Pero cada consumidor solo ve
    // la parte que le importa.
    //
    // Form_Sistema declara:
    //     private IRegistroPeaje _registro;
    //     private IBusquedaPeaje _busqueda;
    //     private ICalculoPeaje  _calculo;
    //
    // Y en el constructor:
    //     var lista = new ListaDoblementeEnlazada(vista);
    //     _registro = lista;
    //     _busqueda = lista;
    //     _calculo  = lista;

    public class ListaDoblementeEnlazadaSOLID : IRegistroPeaje, IBusquedaPeaje, ICalculoPeaje
    {
        private readonly List<RegistroPeaje> _datos = new List<RegistroPeaje>();
        private readonly IVistaPeaje _vista;

        public ListaDoblementeEnlazadaSOLID(IVistaPeaje vista)
        {
            _vista = vista;
        }

        // ── IRegistroPeaje ────────────────────────────────────────────
        public void AgregarRegistro(RegistroPeaje registro)
        {
            if (ExistePlaca(registro.Placa))
            {
                _vista.MostrarMensaje("La placa " + registro.Placa + " ya existe en el registro.");
                return;
            }
            _datos.Insert(0, registro); // inserta al inicio como la lista original
            _vista.ActualizarListaVehiculos(_datos);
        }

        public void EliminarPorPlaca(string placa)
        {
            var encontrado = _datos.Find(r => r.Placa == placa);
            if (encontrado != null)
            {
                _datos.Remove(encontrado);
                _vista.MostrarMensaje("Registro eliminado correctamente.");
                _vista.ActualizarListaVehiculos(_datos);
            }
        }

        public void LimpiarTodos()
        {
            if (_datos.Count == 0)
            {
                _vista.MostrarMensaje("No hay nada que limpiar, registro vacío.");
                return;
            }
            _datos.Clear();
            _vista.ActualizarListaVehiculos(_datos);
            _vista.MostrarMensaje("Registro limpiado.");
        }

        public List<RegistroPeaje> ObtenerTodos() => new List<RegistroPeaje>(_datos);

        // ── IBusquedaPeaje ────────────────────────────────────────────
        public bool ExistePlaca(string placa)
            => _datos.Exists(r => r.Placa == placa);

        public RegistroPeaje BuscarPorPlaca(string placa)
            => _datos.Find(r => r.Placa == placa);

        // ── ICalculoPeaje ─────────────────────────────────────────────
        public double CalcularSumaTotal()
        {
            double suma = 0;
            foreach (var r in _datos) suma += r.TarifaTotal;
            return suma;
        }

        public int ContarVehiculos() => _datos.Count;
    }
}
