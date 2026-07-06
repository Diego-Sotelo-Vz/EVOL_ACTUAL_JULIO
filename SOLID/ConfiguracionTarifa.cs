// ============================================================
// PRINCIPIO: SRP — Responsabilidad Única
// ARCHIVO:   ConfiguracionTarifa.cs
// RAMA:      franccesca
// COMMIT:    1 — Entidad ConfiguracionTarifa
//
// Clase modelo que representa una tarifa editable.
// Solo contiene datos, sin lógica de negocio ni UI.
// Antes las tarifas eran un array fijo en CalculadoraTarifas.
// Ahora son objetos editables desde la pantalla de configuración.
// ============================================================

namespace Proyecto_EDD.SOLID
{
    public class ConfiguracionTarifa
    {
        // Índice del tipo de vehículo (coincide con el índice del ComboBox)
        public int TipoVehiculo { get; set; }

        // Nombre descriptivo del tipo de vehículo
        public string NombreTipo { get; set; }

        // Tarifa base en soles
        public double TarifaBase { get; set; }

        // Constructor completo
        public ConfiguracionTarifa(int tipo, string nombre, double tarifa)
        {
            TipoVehiculo = tipo;
            NombreTipo   = nombre;
            TarifaBase   = tarifa;
        }

        // Representación de texto para mostrar en listas
        public override string ToString()
        {
            return $"{NombreTipo} → S/ {TarifaBase:F2}";
        }
    }
}
