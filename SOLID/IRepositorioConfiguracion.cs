// ============================================================
// PRINCIPIO: DIP — Inversión de Dependencias
// ARCHIVO:   IRepositorioConfiguracion.cs
// RAMA:      franccesca
// COMMIT:    1 — Interfaz del repositorio de configuración
//
// Interfaz que define el contrato para leer y guardar
// la configuración de tarifas. CalculadoraTarifas depende
// de esta interfaz, no de una implementación concreta.
// Si mañana se guarda en base de datos, solo se crea
// una nueva clase que implemente esta interfaz.
// ============================================================

using System.Collections.Generic;

namespace Proyecto_EDD.SOLID
{
    public interface IRepositorioConfiguracion
    {
        // Obtiene todas las tarifas configuradas
        List<ConfiguracionTarifa> ObtenerTarifas();

        // Obtiene la tarifa de un tipo de vehículo específico
        double ObtenerTarifa(int tipoVehiculo);

        // Actualiza la tarifa de un tipo de vehículo
        void ActualizarTarifa(int tipoVehiculo, double nuevaTarifa);

        // Restaura todas las tarifas a los valores originales
        void RestaurarDefecto();
    }
}
