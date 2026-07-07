using Proyecto_EDD.SOLID;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_EDD
{
    public partial class FormHistorialTurnos : Form
    {
        private readonly IRepositorioSesion _repositorio;
        private List<RegistroSesion> _sesiones;

        // Referencia al form principal para volver
        private readonly Form_Sistema _formPrincipal;

        public FormHistorialTurnos(IRepositorioSesion repositorio, Form_Sistema formPrincipal)
        {
            InitializeComponent();
            _repositorio = repositorio;
            _formPrincipal = formPrincipal;
        }

        // ── Configura las columnas del DataGridView ────────────────
        private void ConfigurarDataGridView()
        {
            dgvSesiones.Columns.Clear();
            dgvSesiones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSesiones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSesiones.AllowUserToAddRows = false;
            dgvSesiones.BackgroundColor = Color.White;

            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUsuario",
                HeaderText = "Usuario",
                ReadOnly = true,
                FillWeight = 60
            });

            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                ReadOnly = true,
                FillWeight = 60
            });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHora",
                HeaderText = "Hora",
                ReadOnly = true,
                FillWeight = 60
            });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "Total",
                ReadOnly = true,
                FillWeight = 60
            });
        }
        private void CargarSesiones()
        {
            dgvSesiones.Rows.Clear();
            _sesiones = _repositorio.ObtenerSesiones();

            foreach (var t in _sesiones)
            {
                dgvSesiones.Rows.Add(t.Usuario, t.Fecha.ToString("dd/MM/yyyy"), t.Hora.ToString(@"hh':'mm':'ss"), t.Total.ToString("F2"));
            }

            lblEstado.Text = "Sesiones cargadas correctamente.";
            lblEstado.ForeColor = Color.DarkGreen;
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            Visible = false;
            _formPrincipal.Show();
        }
        // ── Cerrar app ─────────────────────────────────────────────
        private void FormHistorialTurnos_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            Visible = false;
            _formPrincipal.Show();
        }

        private void FormHistorialTurnos_Load_1(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            CargarSesiones();
        }

        private void dgvSesiones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
