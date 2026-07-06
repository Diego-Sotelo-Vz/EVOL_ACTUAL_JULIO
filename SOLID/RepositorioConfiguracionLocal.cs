// ============================================================
// PRINCIPIO: DIP + SRP
// ARCHIVO:   RepositorioConfiguracionLocal.cs
// RAMA:      franccesca
// COMMIT:    2 — Implementación en memoria del repositorio
//
// Implementación concreta de IRepositorioConfiguracion.
// Guarda las tarifas en memoria durante la sesión.
// Si se cierra la app, se restauran los valores por defecto.
// Cumple OCP: si se quiere persistencia en archivo o BD,
// se crea otra implementación sin tocar esta clase.
// ============================================================

using System.Collections.Generic;

namespace Proyecto_EDD.SOLID
{
    public class RepositorioConfiguracionLocal : IRepositorioConfiguracion
    {
        // Tarifas editables en memoria
        private readonly List<ConfiguracionTarifa> _tarifas;

        // Tarifas por defecto (igual que el array original de CalculadoraTarifas)
        private readonly double[] _tarifasDefecto = {
             5.90,  // Ligero (1 eje)
            11.80,  // Pesado 2 ejes
            17.70,  // Pesado 3 ejes
            23.60,  // Pesado 4 ejes
            29.50,  // Pesado 5 ejes
            35.40,  // Pesado 6 ejes
            41.30,  // Pesado 7 ejes
            47.20,  // Pesado 8 ejes
            53.10,  // Pesado 9 ejes
            59.00   // Pesado 10 ejes
        };

        private readonly string[] _nombresTipo = {
            "Ligero +2 ejes",
            "Pesado +2 ejes",
            "Pesado +3 ejes",
            "Pesado +4 ejes",
            "Pesado +5 ejes",
            "Pesado +6 ejes",
            "Pesado +7 ejes",
            "Pesado +8 ejes",
            "Pesado +9 ejes",
            "Pesado +10 ejes"
        };

        public RepositorioConfiguracionLocal()
        {
            _tarifas = new List<ConfiguracionTarifa>();
            InicializarTarifas();
        }

        private void InicializarTarifas()
        {
            _tarifas.Clear();
            for (int i = 0; i < _tarifasDefecto.Length; i++)
            {
                _tarifas.Add(new ConfiguracionTarifa(i, _nombresTipo[i], _tarifasDefecto[i]));
            }
        }

        public List<ConfiguracionTarifa> ObtenerTarifas()
        {
            return new List<ConfiguracionTarifa>(_tarifas);
        }

        public double ObtenerTarifa(int tipoVehiculo)
        {
            if (tipoVehiculo >= 0 && tipoVehiculo < _tarifas.Count)
                return _tarifas[tipoVehiculo].TarifaBase;
            return 0.0;
        }

        public void ActualizarTarifa(int tipoVehiculo, double nuevaTarifa)
        {
            if (tipoVehiculo >= 0 && tipoVehiculo < _tarifas.Count && nuevaTarifa > 0)
                _tarifas[tipoVehiculo].TarifaBase = nuevaTarifa;
        }

        public void RestaurarDefecto()
        {
            InicializarTarifas();
        }
    }
}
