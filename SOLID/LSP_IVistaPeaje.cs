// ============================================================
// PRINCIPIO: L — Sustitución de Liskov (LSP)
// ARCHIVO:   LSP_IVistaPeaje.cs
//
// PROBLEMA ORIGINAL:
//   ListaDoblementeEnlazada tenía una referencia directa a Form_Sistema:
//       Form_Sistema Form2;
//       public ListaDoblementeEnlazada(Form_Sistema form) { Form2 = form; }
//
//   Esto significa que la lista SOLO puede funcionar dentro de Form_Sistema.
//   No puede ser usada en otro formulario ni en tests, porque está atada
//   a una clase concreta.
//
//   Si quisieras crear un Form_SistemaAdmin que extienda Form_Sistema,
//   no podrías garantizar que la lista funcione igual con él,
//   porque el contrato es con la clase concreta, no con una abstracción.
//
// SOLUCIÓN:
//   Definir una interfaz IVistaPeaje. Cualquier formulario que la implemente
//   puede ser "enchufado" a la lista. La lista ya no sabe con QUÉ form
//   trabaja, solo sabe QUÉ operaciones puede pedirle.
//   → Liskov garantiza: cualquier implementador de IVistaPeaje
//     puede reemplazar a otro sin romper la lista.
// ============================================================

using System.Collections.Generic;
using System.Windows.Forms;

namespace Proyecto_EDD.SOLID
{
    // ── INTERFAZ (el contrato que la lista necesita del formulario) ───
    public interface IVistaPeaje
    {
        /// <summary>
        /// Muestra un mensaje al usuario (reemplaza los MessageBox
        /// que estaban hardcodeados dentro de ListaDoblementeEnlazada).
        /// </summary>
        void MostrarMensaje(string mensaje);

        /// <summary>
        /// Recibe la lista de registros para actualizar la vista (ListView).
        /// La lista de datos ya no manipula controles UI directamente.
        /// </summary>
        void ActualizarListaVehiculos(List<RegistroPeaje> registros);
    }

    // ── MODELO DE DATOS SIMPLE ────────────────────────────────────────
    // Representa un registro de peaje (antes eran los campos del Nodo).
    // Separado aquí para que IVistaPeaje no dependa de WinForms ni del Nodo.
    public class RegistroPeaje
    {
        public string Placa           { get; set; }
        public System.DateTime Fecha  { get; set; }
        public System.TimeSpan Hora   { get; set; }
        public int TipoVehiculo       { get; set; }
        public double Tarifa          { get; set; }
        public int MetodoPago         { get; set; }
        public double Descuento       { get; set; }
        public double TarifaTotal     { get; set; }
    }

    // ── EJEMPLO DE IMPLEMENTACIÓN ─────────────────────────────────────
    // Form_Sistema implementaría IVistaPeaje así:
    //
    // public partial class Form_Sistema : Form, IVistaPeaje
    // {
    //     public void MostrarMensaje(string mensaje)
    //         => MessageBox.Show(mensaje);
    //
    //     public void ActualizarListaVehiculos(List<RegistroPeaje> registros)
    //     {
    //         ListPeajes.Items.Clear();
    //         foreach (var r in registros)
    //         {
    //             var item = new ListViewItem(r.Placa);
    //             item.SubItems.Add(r.Fecha.ToShortDateString());
    //             item.SubItems.Add(r.Hora.ToString());
    //             item.SubItems.Add(r.TarifaTotal.ToString("F2"));
    //             ListPeajes.Items.Add(item);
    //         }
    //     }
    // }
    //
    // Y la lista se crearía así (ya no necesita el form concreto):
    //     IVistaPeaje vista = this; // Form_Sistema implementa IVistaPeaje
    //     var lista = new ListaDoblementeEnlazada(vista);
}
