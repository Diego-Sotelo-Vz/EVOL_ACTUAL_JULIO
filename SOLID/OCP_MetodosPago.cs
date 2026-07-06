// ============================================================
// PRINCIPIO: O — Abierto/Cerrado (OCP)
// ARCHIVO:   OCP_MetodosPago.cs
//
// PROBLEMA ORIGINAL:
//   En Form2.cs, el método ComboMetodoPago_SelectedIndexChanged
//   usaba un switch con casos hardcodeados:
//       case 1: descuento = 0.05; break;
//       case 2: descuento = 0.05; break;
//       case 3: descuento = 0.12; break;
//       ...
//   Si querías agregar "Yape" o "Plin", tenías que MODIFICAR
//   ese switch, violando el principio Open/Closed.
//
// SOLUCIÓN:
//   - La interfaz IMetodoPago está CERRADA a modificación.
//   - Para agregar un nuevo método de pago, solo creas una nueva
//     clase que implemente la interfaz. No tocas nada existente.
// ============================================================

namespace Proyecto_EDD.SOLID
{
    // ── INTERFAZ BASE (cerrada a modificación) ────────────────────
    // Define el contrato que todo método de pago debe cumplir.
    // Nunca se modifica; solo se extiende con nuevas clases.
    public interface IMetodoPago
    {
        string Nombre { get; }
        double ObtenerDescuento();
    }

    // ── IMPLEMENTACIONES CONCRETAS (abiertas a extensión) ─────────
    // Cada clase = un método de pago. Agregar uno nuevo = nueva clase.

    public class PagoEfectivo : IMetodoPago
    {
        public string Nombre => "Efectivo";
        public double ObtenerDescuento() => 0.0; // Sin descuento
    }

    public class PagoTarjetaDebito : IMetodoPago
    {
        public string Nombre => "Tarjeta Débito";
        public double ObtenerDescuento() => 0.05; // 5% descuento
    }

    public class PagoTarjetaCredito : IMetodoPago
    {
        public string Nombre => "Tarjeta Crédito";
        public double ObtenerDescuento() => 0.05; // 5% descuento
    }

    public class PagoTransferencia : IMetodoPago
    {
        public string Nombre => "Transferencia Bancaria";
        public double ObtenerDescuento() => 0.12; // 12% descuento
    }

    public class PagoConvenio : IMetodoPago
    {
        public string Nombre => "Convenio Empresarial";
        public double ObtenerDescuento() => 0.15; // 15% descuento
    }

    public class PagoApp : IMetodoPago
    {
        public string Nombre => "App Peaje";
        public double ObtenerDescuento() => 0.10; // 10% descuento
    }

    // ── EJEMPLO DE EXTENSIÓN SIN MODIFICAR NADA ───────────────────
    // Si mañana el sistema necesita Yape, solo agregamos esta clase.
    // No se toca nada de lo anterior. Eso es Open/Closed.
    public class PagoYape : IMetodoPago
    {
        public string Nombre => "Yape";
        public double ObtenerDescuento() => 0.08; // 8% descuento
    }
}
