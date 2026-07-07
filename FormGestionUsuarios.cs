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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {

        }
    }
}
