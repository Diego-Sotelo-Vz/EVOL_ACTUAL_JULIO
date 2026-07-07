using System;
using System.Windows.Forms;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    public partial class FormGestionUsuarios : Form
    {
        private readonly IGestionUsuarios _gestionUsuarios;
        private readonly Form_Sistema _formPrincipal;

        public FormGestionUsuarios(IGestionUsuarios gestionUsuarios, Form_Sistema formPrincipal)
        {
            InitializeComponent();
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

        // Doble clic en el evento CellClick del DataGridView
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
                txtUsuario.Text = fila.Cells[0].Value.ToString();
                txtContrasena.Text = fila.Cells[1].Value.ToString();

                string rolStr = fila.Cells[2].Value.ToString();
                cboRol.SelectedItem = rolStr == "Administrador" ? RolUsuario.Administrador : RolUsuario.Cajero;

                txtUsuario.Enabled = false; // Bloquea la edición del ID/Nombre de usuario
            }
        }

        // Doble clic en el botón btnLimpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtContrasena.Text = "";
            cboRol.SelectedIndex = -1;
            txtUsuario.Enabled = true; // Permite crear un usuario nuevo
            txtUsuario.Focus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvUsuarios_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {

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
            btnLimpiar_Click(null, null); // Limpia los campos después de guardar
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            _formPrincipal.Show();
        }
    }
}
