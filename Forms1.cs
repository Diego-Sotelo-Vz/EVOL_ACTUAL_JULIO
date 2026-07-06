using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    public partial class Forms1 : Form
    {
        Form_Sistema Form2;

        private readonly IServicioAutenticacion _authService;

        public Forms1()
        {
            InitializeComponent();
            _authService = new AutenticacionLocal();
            Form2 = new Form_Sistema(this);
        }

        private void Forms1_Load(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            comboBoxTipo.Items.Add("Seleccione su puesto.");
            comboBoxTipo.SelectedIndex = 0;
            comboBoxTipo.Items.Add("Operario de caja.");
            comboBoxTipo.Items.Add("Administrador.");
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnIngreso_Click(object sender, EventArgs e)
        {
            string privilegio = comboBoxTipo.SelectedItem.ToString();

            if (privilegio == "Seleccione su puesto.")
            {
                MessageBox.Show("Puesto no seleccionado.");
                return;
            }

            ResultadoLogin resultado = _authService.Autenticar(
                txtUsuario.Text,
                txtContraseña.Text,
                privilegio
            );

            if (resultado.Exitoso)
            {
                Visible = false;
                MessageBox.Show(resultado.Mensaje);
                ConfigurarVistaPorRol(resultado.Rol);
                Form2.Show();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje);
                txtUsuario.Clear();
                txtContraseña.Clear();
            }
        }

        // SRP: configuración visual separada de la lógica de login
        private void ConfigurarVistaPorRol(RolUsuario rol)
        {
            if (rol == RolUsuario.Administrador)
            {
                Form2.lblCajero.Visible = false;
                Form2.lblAdministrador.Visible = true;
                Form2.btnCuentadia.Enabled = true;
                Form2.btnConfiguracion.Visible = true;
                Form2.btnConfiguracion.Visible = true;   // ← visible para admin
                Form2.lblAdministrador.Text = "ADMINISTRADOR";
            }
            else if (rol == RolUsuario.Cajero)
            {
                Form2.lblAdministrador.Visible = false;
                Form2.lblCajero.Visible = true;
                Form2.btnCuentadia.Enabled = false;
                Form2.btnConfiguracion.Visible = false;  // ← oculto para cajero
                Form2.lblCajero.Text = "CAJERO";
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void txtUsuario_Enter(object sender, EventArgs e) { }
        private void txtUsuario_Leave(object sender, EventArgs e) { }
        private void txtContraseña_Enter(object sender, EventArgs e) { }
        private void txtContraseña_Leave(object sender, EventArgs e) { }
        private void txtUsuario_TextChanged(object sender, EventArgs e) { }
        private void txtContraseña_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void comboBoxTipo_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
    }
}
