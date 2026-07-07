using System;
using System.Windows.Forms;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    public partial class FormGestionUsuarios : Form
    {
        private readonly IGestionUsuarios _gestionUsuarios;
        private readonly Form_Sistema _formPrincipal;

        // ¡ESTE CONSTRUCTOR ES EL QUE RECUPERA EL DISEÑO VISUAL!
        public FormGestionUsuarios(IGestionUsuarios gestionUsuarios, Form_Sistema formPrincipal)
        {
            InitializeComponent(); // <--- Esta es la línea mágica que faltaba
            _gestionUsuarios = gestionUsuarios;
            _formPrincipal = formPrincipal;
        }

        private void FormGestionUsuarios_Load(object sender, EventArgs e)
        {
            cboRol.Items.Add(RolUsuario.Administrador);
            cboRol.Items.Add(RolUsuario.Cajero);
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            dgvUsuarios.Rows.Clear();
            var lista = _gestionUsuarios.ObtenerListaUsuarios();
            foreach (var user in lista)
            {
                dgvUsuarios.Rows.Add(user.Key, user.Value.contrasena, user.Value.rol);
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
                txtUsuario.Text = fila.Cells[0].Value?.ToString();
                txtContrasena.Text = fila.Cells[1].Value?.ToString();

                string rolStr = fila.Cells[2].Value?.ToString();
                cboRol.SelectedItem = rolStr == "Administrador" ? RolUsuario.Administrador : RolUsuario.Cajero;

                txtUsuario.Enabled = false; // Bloquea la edición del usuario
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtContrasena.Text = "";
            cboRol.SelectedIndex = -1;
            txtUsuario.Enabled = true;
            txtUsuario.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasena.Text) ||
                cboRol.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos requeridos.",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RolUsuario rol = (RolUsuario)cboRol.SelectedItem;
            _gestionUsuarios.GuardarUsuario(txtUsuario.Text, txtContrasena.Text, rol);

            MessageBox.Show("Usuario registrado/actualizado exitosamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            CargarUsuarios();
            btnLimpiar_Click(null, null);
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            _formPrincipal.Show();
        }
    }
}