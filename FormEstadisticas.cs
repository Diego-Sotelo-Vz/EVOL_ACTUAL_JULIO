// ============================================================
// PANTALLA NUEVA: FormEstadisticas.cs
// AUTOR:         Randy
//
// PROPÓSITO:
//   Mostrar un gráfico de barras con la cantidad de vehículos
//   registrados EN EL DÍA, agrupados por tipo de vehículo
//   (Ligero +2 ejes, Pesado +2 ejes, ... Pesado +10 ejes).
//
// DISEÑO:
//   Es una pantalla aparte (no reemplaza ni modifica Form_Sistema).
//   Se abre desde el panel "Otros" con un botón nuevo, igual que
//   btnVoucher o btnCuentadia, y se puede volver al sistema desde ahí.
//
// PRINCIPIOS SOLID APLICADOS (siguiendo el resto del proyecto):
//   SRP: este form solo se encarga de mostrar estadísticas.
//        No registra, no elimina, no calcula tarifas.
//   DIP: recibe IRegistroPeaje por constructor (ya existía la
//        interfaz con ObtenerTodos()); no crea ni conoce la
//        lista concreta, ni sabe cómo se guardan los datos.
//
// CÓMO SE ABRE:
//   Desde Form2.cs, botón "btnEstadisticas" dentro de Panelotros:
//       FormEstadisticas frm = new FormEstadisticas(_registro, this);
//       frm.Show();
// ============================================================

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    public partial class FormEstadisticas : Form
    {
        // DIP: recibe la dependencia, no la crea
        private readonly IRegistroPeaje _registro;

        // Referencia al form principal para volver
        private readonly Form_Sistema _formPrincipal;

        public FormEstadisticas(IRegistroPeaje registro, Form_Sistema formPrincipal)
        {
            InitializeComponent();
            _registro = registro;
            _formPrincipal = formPrincipal;
        }

        // ── Al cargar el formulario ────────────────────────────────
        private void FormEstadisticas_Load(object sender, EventArgs e)
        {
            CargarGrafico();
        }

        // ── Construye el gráfico de barras ─────────────────────────
        private void CargarGrafico()
        {
            // Solo los registros del día de hoy
            var registrosHoy = _registro.ObtenerTodos()
                .Where(r => r.Fecha.Date == DateTime.Today)
                .ToList();

            // Nombres de los tipos de vehículo, tomados del combo
            // de Form_Sistema para no duplicar la lista en dos sitios.
            var tiposVehiculo = _formPrincipal.ComboUnidadMedida.Items;

            chartVehiculos.Series.Clear();

            Series serie = new Series("Vehículos")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            for (int i = 0; i < tiposVehiculo.Count; i++)
            {
                int cantidad = registrosHoy.Count(r => r.TipoVehiculo == i);
                serie.Points.AddXY(tiposVehiculo[i].ToString(), cantidad);
            }

            chartVehiculos.Series.Add(serie);
            chartVehiculos.ChartAreas[0].AxisX.Interval = 1;
            chartVehiculos.ChartAreas[0].AxisY.Title = "Cantidad";
            chartVehiculos.ChartAreas[0].AxisX.LabelStyle.Angle = -35;

            lblTotal.Text = "Total de vehículos registrados hoy: " + registrosHoy.Count;
        }

        // ── Refrescar por si se registraron vehículos mientras
        //    esta pantalla estaba abierta ──────────────────────────
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarGrafico();
        }

        // ── Volver al sistema ──────────────────────────────────────
        private void btnVolver_Click(object sender, EventArgs e)
        {
            Visible = false;
            _formPrincipal.Show();
        }

        // ── Cerrar app ─────────────────────────────────────────────
        private void FormEstadisticas_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
