// ============================================================
// PANTALLA NUEVA: FormConfiguracion.cs
// RAMA:          franccesca
// COMMITS:       3 y 4
//
// PROPÓSITO:
//   Permite al Administrador ver y editar las tarifas base
//   por tipo de vehículo directamente desde la interfaz,
//   sin necesidad de modificar el código fuente.
//
// PRINCIPIOS SOLID APLICADOS:
//   SRP: este form solo gestiona la configuración de tarifas.
//        No registra vehículos, no autentica, no genera reportes.
//   DIP: recibe IRepositorioConfiguracion por constructor.
//        No sabe si los datos vienen de memoria, archivo o BD.
//   OCP: si se agrega un nuevo tipo de vehículo, solo se
//        actualiza el repositorio. Este form no se modifica.
//
// CÓMO ABRIRLA:
//   Desde Form2.cs (solo si el rol es Administrador):
//   FormConfiguracion frm = new FormConfiguracion(_repositorioConfig);
//   frm.Show();
// ============================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    public partial class FormConfiguracion : Form
    {
        // DIP: recibe la dependencia, no la crea
        private readonly IRepositorioConfiguracion _repositorio;
        private List<ConfiguracionTarifa> _tarifas;

        // Referencia al form principal para volver
        private readonly Form_Sistema _formPrincipal;

        public FormConfiguracion(IRepositorioConfiguracion repositorio, Form_Sistema formPrincipal)
        {
            InitializeComponent();
            _repositorio   = repositorio;
            _formPrincipal = formPrincipal;
        }

        // ── Al cargar el formulario ────────────────────────────────
        private void FormConfiguracion_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            CargarTarifas();
        }

        // ── Configura las columnas del DataGridView ────────────────
        private void ConfigurarDataGridView()
        {
            dgvTarifas.Columns.Clear();
            dgvTarifas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTarifas.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;
            dgvTarifas.AllowUserToAddRows  = false;
            dgvTarifas.BackgroundColor     = Color.White;

            dgvTarifas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name           = "colTipo",
                HeaderText     = "Tipo de Vehículo",
                ReadOnly       = true,
                FillWeight     = 60
            });

            dgvTarifas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name           = "colTarifa",
                HeaderText     = "Tarifa Base (S/)",
                ReadOnly       = false,  // editable
                FillWeight     = 40
            });
        }

        // ── Carga las tarifas del repositorio al DataGridView ─────
        private void CargarTarifas()
        {
            dgvTarifas.Rows.Clear();
            _tarifas = _repositorio.ObtenerTarifas();

            foreach (var t in _tarifas)
            {
                dgvTarifas.Rows.Add(t.NombreTipo, t.TarifaBase.ToString("F2"));
            }

            lblEstado.Text      = "Tarifas cargadas correctamente.";
            lblEstado.ForeColor = Color.DarkGreen;
        }

        // ── Guardar cambios ────────────────────────────────────────
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int errores = 0;

            for (int i = 0; i < dgvTarifas.Rows.Count; i++)
            {
                string valor = dgvTarifas.Rows[i].Cells["colTarifa"].Value?.ToString();

                if (double.TryParse(valor, out double nuevaTarifa) && nuevaTarifa > 0)
                {
                    _repositorio.ActualizarTarifa(i, nuevaTarifa);
                }
                else
                {
                    dgvTarifas.Rows[i].DefaultCellStyle.BackColor = Color.MistyRose;
                    errores++;
                }
            }

            if (errores == 0)
            {
                lblEstado.Text      = "✓ Tarifas actualizadas correctamente.";
                lblEstado.ForeColor = Color.DarkGreen;
                MessageBox.Show("Tarifas guardadas. Los nuevos registros usarán estas tarifas.",
                    "Configuración guardada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblEstado.Text      = $"⚠ {errores} tarifa(s) con valor inválido. Corrígelas.";
                lblEstado.ForeColor = Color.DarkRed;
            }
        }

        // ── Restaurar valores por defecto ──────────────────────────
        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "¿Restaurar todas las tarifas a los valores originales?",
                "Confirmar restauración",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _repositorio.RestaurarDefecto();
                CargarTarifas();
                MessageBox.Show("Tarifas restauradas a valores originales.",
                    "Restauración completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Volver al sistema ──────────────────────────────────────
        private void btnVolver_Click(object sender, EventArgs e)
        {
            Visible = false;
            _formPrincipal.Show();
        }

        // ── Cerrar app ─────────────────────────────────────────────
        private void FormConfiguracion_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // ── Resaltar celda seleccionada ───────────────────────────
        private void dgvTarifas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                lblEstado.Text      = $"Editando: {dgvTarifas.Rows[e.RowIndex].Cells["colTipo"].Value}";
                lblEstado.ForeColor = Color.DarkBlue;
            }
        }
    }
}
