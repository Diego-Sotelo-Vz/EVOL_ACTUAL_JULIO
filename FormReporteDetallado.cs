using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    // ── FormReporteDetallado ──────────────────────────────────────
    // Reporte diario de vehículos registrados, con filtro por fecha
    // y por tipo de vehículo. Reutiliza los registros ya existentes
    // en el sistema (IRegistroPeaje) a través de Form_Sistema, sin
    // duplicar el almacenamiento de datos.
    public partial class FormReporteDetallado : Form
    {
        private readonly Form_Sistema _formPrincipal;

        // Mismo orden que ComboUnidadMedida en Form_Sistema.
        private readonly string[] _tiposVehiculo =
        {
            "Ligero +2 ejes.",
            "Pesado +2 ejes.",
            "Pesado +3 ejes.",
            "Pesado +4 ejes.",
            "Pesado +5 ejes.",
            "Pesado +6 ejes.",
            "Pesado +7 ejes.",
            "Pesado +8 ejes.",
            "Pesado +9 ejes.",
            "Pesado +10 ejes"
        };

        // Mismo orden que ComboMetodoPago en Form_Sistema.
        private readonly string[] _metodosPago =
        {
            "Efectivo/Otra Tarjeta.",
            "Visa.",
            "Mastercard.",
            "American Express.",
            "Dinners Club.",
            "Tarjeta Oh!"
        };

        public FormReporteDetallado(Form_Sistema formPrincipal)
        {
            InitializeComponent();
            _formPrincipal = formPrincipal;
        }

        private void FormReporteDetallado_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Today;

            cboTipoVehiculo.Items.Clear();
            cboTipoVehiculo.Items.Add("Todos los tipos de vehículo");
            foreach (var tipo in _tiposVehiculo)
                cboTipoVehiculo.Items.Add(tipo);
            cboTipoVehiculo.SelectedIndex = 0;

            GenerarReporte();
        }

        // ── Botón Generar Reporte ─────────────────────────────────
        private void btnGenerar_Click(object sender, EventArgs e) => GenerarReporte();

        private void GenerarReporte()
        {
            lvReporte.Items.Clear();

            List<RegistroPeaje> registros = _formPrincipal.ObtenerRegistrosParaReporte();

            DateTime fechaFiltro = dtpFecha.Value.Date;
            int filtroTipo = cboTipoVehiculo.SelectedIndex - 1; // -1 = "Todos"

            var filtrados = registros
                .Where(r => r.Fecha.Date == fechaFiltro)
                .Where(r => filtroTipo < 0 || r.TipoVehiculo == filtroTipo)
                .OrderBy(r => r.Hora)
                .ToList();

            double totalRecaudado = 0;

            foreach (var r in filtrados)
            {
                var item = new ListViewItem(r.Placa);
                item.SubItems.Add(r.Fecha.ToShortDateString());
                item.SubItems.Add(r.Hora.ToString());
                item.SubItems.Add(ObtenerTexto(_tiposVehiculo, r.TipoVehiculo));
                item.SubItems.Add(ObtenerTexto(_metodosPago, r.MetodoPago));
                item.SubItems.Add(r.Tarifa.ToString("F2"));
                item.SubItems.Add(r.Descuento.ToString("F2"));
                item.SubItems.Add(r.TarifaTotal.ToString("F2"));
                lvReporte.Items.Add(item);

                totalRecaudado += r.TarifaTotal;
            }

            lblTotalRegistros.Text = "Total de vehículos: " + filtrados.Count;
            lblTotalRecaudado.Text = "Total recaudado: S/ " + totalRecaudado.ToString("F2");
        }

        private static string ObtenerTexto(string[] lista, int indice)
            => (indice >= 0 && indice < lista.Length) ? lista[indice] : "-";

        // ── Botón Volver ───────────────────────────────────────────
        private void btnVolver_Click(object sender, EventArgs e)
        {
            Visible = false;
            _formPrincipal.Show();
        }

        // Al cerrar con la "X" regresamos al menú principal en vez de cerrar la app.
        private void FormReporteDetallado_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            btnVolver_Click(sender, EventArgs.Empty);
        }
    }
}
