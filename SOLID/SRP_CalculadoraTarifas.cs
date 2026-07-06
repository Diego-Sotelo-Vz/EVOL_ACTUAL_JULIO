// ============================================================
// PRINCIPIO: SRP + DIP
// ARCHIVO:   SRP_CalculadoraTarifas.cs  (ACTUALIZADO)
// RAMA:      franccesca
// COMMIT:    2 — CalculadoraTarifas ahora usa IRepositorioConfiguracion
//
// CAMBIO RESPECTO A LA VERSIÓN ANTERIOR:
//   Antes: las tarifas eran un array fijo dentro de esta clase.
//   Ahora: recibe IRepositorioConfiguracion por constructor (DIP).
//   Las tarifas se leen del repositorio, que puede ser editado
//   desde la nueva pantalla FormConfiguracion.
// ============================================================

namespace Proyecto_EDD.SOLID
{
    public class CalculadoraTarifas
    {
        // DIP: depende de la interfaz, no de la implementación concreta
        private readonly IRepositorioConfiguracion _repositorio;

        // Constructor con inyección de dependencia
        public CalculadoraTarifas(IRepositorioConfiguracion repositorio)
        {
            _repositorio = repositorio;
        }

        /// <summary>
        /// Devuelve la tarifa según el tipo de vehículo.
        /// Ahora la obtiene del repositorio (editable desde UI).
        /// </summary>
        public double ObtenerTarifa(int tipoVehiculo)
        {
            return _repositorio.ObtenerTarifa(tipoVehiculo);
        }

        /// <summary>
        /// Aplica el descuento y devuelve la tarifa total.
        /// </summary>
        public double AplicarDescuento(double tarifa, double descuento)
        {
            return tarifa - (tarifa * descuento);
        }

        /// <summary>
        /// Suma todas las tarifas totales de una colección.
        /// </summary>
        public double CalcularSumaTotal(System.Collections.Generic.IEnumerable<double> tarifas)
        {
            double suma = 0;
            foreach (var t in tarifas) suma += t;
            return suma;
        }
    }
}
