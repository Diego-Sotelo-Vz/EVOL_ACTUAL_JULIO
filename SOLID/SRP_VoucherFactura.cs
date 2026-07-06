// ============================================================
// PRINCIPIO: S — Responsabilidad Única (SRP)
// ARCHIVO:   SRP_VoucherFactura.cs
//
// PROBLEMA ORIGINAL en VoucherFactura.cs:
//   La clase VoucherFactura hacía DOS cosas a la vez:
//     1. Formatear el texto del voucher (TextoIzquierda, TextoCentro)
//     2. Construir el contenido del ticket (EncabezadoFactura, InfoConEncabezado)
//   Y VoucherPorPlaca.cs además generaba el PDF encima de todo eso.
//   Una clase = una razón para cambiar. Aquí había tres razones.
//
// SOLUCIÓN — 2 clases con responsabilidad única cada una:
//   · FormateadorTextoVoucher → SOLO da formato al texto (centrar, izquierda)
//   · ConstructorContenidoVoucher → SOLO construye el contenido del ticket
//
//   La generación del PDF sigue en VoucherPorPlaca.cs (su responsabilidad
//   es la pantalla/UI), pero ahora delega el contenido a estas clases.
// ============================================================

using System.Text;

namespace Proyecto_EDD.SOLID
{
    // ── CLASE 1: solo da formato al texto ────────────────────────
    // Si mañana necesitas cambiar el ancho del ticket de 80 a 120
    // caracteres, solo tocas ESTA clase. No tocas el contenido.
    public class FormateadorTextoVoucher
    {
        private readonly int _maxCaracteres;

        public FormateadorTextoVoucher(int maxCaracteres = 80)
        {
            _maxCaracteres = maxCaracteres;
        }

        public void AgregarIzquierda(StringBuilder sb, string texto)
        {
            if (texto.Length > _maxCaracteres)
            {
                int pos = 0;
                for (int len = texto.Length; len > _maxCaracteres; len -= _maxCaracteres)
                {
                    sb.AppendLine(texto.Substring(pos, _maxCaracteres));
                    pos += _maxCaracteres;
                }
                sb.AppendLine(texto.Substring(pos));
            }
            else
            {
                sb.AppendLine(texto);
            }
        }

        public void AgregarCentro(StringBuilder sb, string texto)
        {
            if (texto.Length <= _maxCaracteres)
            {
                int espacios = (_maxCaracteres - texto.Length) / 2;
                sb.AppendLine(new string(' ', espacios) + texto);
            }
            else
            {
                AgregarIzquierda(sb, texto);
            }
        }
    }

    // ── CLASE 2: solo construye el contenido del voucher ─────────
    // Si mañana necesitas cambiar qué datos aparecen en el ticket
    // (agregar RUC, cambiar el nombre del peaje, etc.), solo tocas
    // ESTA clase. El formato de texto no se toca.
    public class ConstructorContenidoVoucher
    {
        private readonly FormateadorTextoVoucher _fmt;
        public StringBuilder Lineas { get; } = new StringBuilder();

        // DIP: recibe el formateador por constructor
        public ConstructorContenidoVoucher(FormateadorTextoVoucher formateador)
        {
            _fmt = formateador;
        }

        public void AgregarEncabezado()
        {
            _fmt.AgregarCentro(Lineas,   "      PEAJE VEHICULAR - AMBO");
            _fmt.AgregarIzquierda(Lineas, "");
            _fmt.AgregarIzquierda(Lineas, "EXPEDIDO: Zona de facturación del peaje.");
            _fmt.AgregarIzquierda(Lineas, "DIRECCIÓN: Carretera central S/N.");
            _fmt.AgregarIzquierda(Lineas, "TELÉFONO: 956-663-760");
            _fmt.AgregarIzquierda(Lineas, "**********************************************");
            _fmt.AgregarIzquierda(Lineas, "ATENDIÓ: Recaudador de peaje.");
            _fmt.AgregarIzquierda(Lineas, "CLIENTE: Público general.");
            _fmt.AgregarIzquierda(Lineas,
                "FECHA: " + System.DateTime.Now.ToShortDateString() +
                "          HORA: " + System.DateTime.Now.ToShortTimeString());
            _fmt.AgregarIzquierda(Lineas, "==============================================");
        }

        public void AgregarTablaVehiculo()
        {
            _fmt.AgregarIzquierda(Lineas, "Placa Vehicular  |  Unidad de medida  |  Tarifa");
            _fmt.AgregarIzquierda(Lineas, "----------------------------------------------");
        }

        public void AgregarDetalleVehiculo(string placa, string unidad, string tarifa)
        {
            _fmt.AgregarIzquierda(Lineas, $"{placa}    |    {unidad}    |    S/{tarifa}");
        }

        public void AgregarTotales(string metodoPago, string descuento, string tarifaTotal)
        {
            _fmt.AgregarIzquierda(Lineas, "==============================================");
            _fmt.AgregarIzquierda(Lineas, "  * MÉTODO DE PAGO: " + metodoPago);
            _fmt.AgregarIzquierda(Lineas, "  * DESCUENTO: "      + descuento + "%");
            _fmt.AgregarIzquierda(Lineas, "  * TARIFA TOTAL: S/" + tarifaTotal);
            _fmt.AgregarIzquierda(Lineas, "==============================================");
            _fmt.AgregarIzquierda(Lineas, "");
            _fmt.AgregarCentro(Lineas,    "      ¡BUEN VIAJE, GRACIAS!");
        }
    }
}
