using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyecto_EDD.SOLID;

namespace Proyecto_EDD
{
    // LSP: Form_Sistema implementa IVistaPeaje
    public partial class Form_Sistema : Form, IVistaPeaje
    {
        Forms1 FormLogin;
        VoucherPorPlaca Form5;
        FormConfiguracion FormConfig;
        FormReporteDetallado FormReporte;
        FormHistorialTurnos FormSesiones;

        // ISP: interfaces segregadas
        private IRegistroPeaje _registro;
        private IBusquedaPeaje _busqueda;
        private ICalculoPeaje _calculo;

        // SRP: calculadora separada — usa repositorio interno
        private readonly IRepositorioConfiguracion _repositorioConfig;
        private IRepositorioSesion _repositorioSesion;
        private readonly CalculadoraTarifas _calculadora;

        // OCP: lista de métodos de pago extensible
        private readonly List<IMetodoPago> _metodosPago = new List<IMetodoPago>
        {
            new PagoEfectivo(),
            new PagoTarjetaDebito(),
            new PagoTarjetaCredito(),
            new PagoTransferencia(),
            new PagoConvenio(),
            new PagoApp()
        };

        int unidad;
        public double tarifa = 0.0;
        int metodo;
        public double descuento = 0.0;

        // ── TU APORTE: Gestión de Usuarios ─────────────────────────
        private void btnGestionUsuarios_Click(object sender, EventArgs e)
        {
            // 1. Ocultamos el menú principal
            this.Visible = false;

            // 2. Instanciamos el servicio de autenticación que modificaste
            Proyecto_EDD.SOLID.AutenticacionLocal authLocal = new Proyecto_EDD.SOLID.AutenticacionLocal();

            // 3. Creamos tu formulario pasándole los parámetros que pide su constructor
            FormGestionUsuarios frmUsuarios = new FormGestionUsuarios(authLocal, this);

            // 4. Mostramos tu pantalla
            frmUsuarios.Show();
        }

        // Constructor original (sin cambios de firma para compatibilidad)
        public Form_Sistema(Forms1 Form2)
        {
            InitializeComponent();

            // DIP: repositorio creado aquí, inyectado en calculadora y FormConfig
            _repositorioConfig = new RepositorioConfiguracionLocal();
            _repositorioSesion = new RepositorioSesion();
            _calculadora = new CalculadoraTarifas(_repositorioConfig);

            // LSP: lista recibe this como IVistaPeaje
            var lista = new ListaDoblementeEnlazadaSOLID(this);
            _registro = lista;
            _busqueda = lista;
            _calculo = lista;

            FormLogin = Form2;
            Form5 = new VoucherPorPlaca(this);
            FormConfig = new FormConfiguracion(_repositorioConfig, this);
            FormSesiones = new FormHistorialTurnos(_repositorioSesion, this);

            ListPeajes.SelectedIndexChanged += ListPeajes_SelectedIndexChanged;
        }

        // ── IVistaPeaje ───────────────────────────────────────────
        public void MostrarMensaje(string mensaje) => MessageBox.Show(mensaje);

        public void ActualizarListaVehiculos(List<RegistroPeaje> registros)
        {
            ListPeajes.Items.Clear();
            foreach (var r in registros)
            {
                ListViewItem item = new ListViewItem(r.Placa);
                item.SubItems.Add(r.Fecha.ToShortDateString());
                item.SubItems.Add(r.Hora.ToString());
                item.SubItems.Add(ComboUnidadMedida.Items[r.TipoVehiculo].ToString());
                item.SubItems.Add(r.Tarifa.ToString("F2"));
                item.SubItems.Add(ComboMetodoPago.Items[r.MetodoPago].ToString());
                item.SubItems.Add(r.Descuento.ToString("F2"));
                item.SubItems.Add(r.TarifaTotal.ToString("F2"));
                ListPeajes.Items.Add(item);
            }
        }

        public void ActualizarRepositorioSesiones(IRepositorioSesion repo)
        {
            _repositorioSesion = repo;
        }

        // ── acceso de solo lectura para el reporte detallado ──
        // FormReporteDetallado consume esto en vez de tocar _registro
        // directamente, respetando el encapsulamiento de Form_Sistema.
        public List<RegistroPeaje> ObtenerRegistrosParaReporte() => _registro.ObtenerTodos();

        // ── botón Configuración de Tarifas ────────────────
        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            Visible = false;
            FormConfig = new FormConfiguracion(_repositorioConfig, this);
            FormConfig.Show();
        }

        private void btnSesiones_Click(object sender, EventArgs e)
        {
            Visible = false;
            // --------- NEW
            double total = _calculo.CalcularSumaTotal();
            _repositorioSesion.ActualizaTotalUltimo(total);
            // ---------------
            FormSesiones = new FormHistorialTurnos(_repositorioSesion, this);
            FormSesiones.Show();
        }

        // ── BOTÓN REPORTE DE SESIONES ───────────────────────
        private void BtnSesiones_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            double total = _calculo.CalcularSumaTotal();
            _repositorioSesion.ActualizaTotalUltimo(total);
            FormSesiones = new FormHistorialTurnos(_repositorioSesion, this);
            FormSesiones.Show();
        }

        // ── BOTÓN REPORTE DETALLADO ───────────────────────
        private void BtnReporteDetallado_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormReporte = new FormReporteDetallado(this);
            FormReporte.Show();
        }

        // ── BOTÓN ESTADÍSTICAS ────────────────────────────
        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormEstadisticas frm = new FormEstadisticas(_registro, this);
            frm.Show();
        }

        // ── SRP: tarifa desde repositorio ────────────────────────
        private void ComboUnidadMedida_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            unidad = ComboUnidadMedida.SelectedIndex;
            txtTarifa.Enabled = false;
            tarifa = _calculadora.ObtenerTarifa(unidad);
            txtTarifa.Text = tarifa.ToString("F2");

            ligero.Visible = (unidad == 0);
            pesado2.Visible = (unidad == 1);
            pesado3.Visible = (unidad == 2);
            pesado4.Visible = (unidad == 3);
            pesado5.Visible = (unidad == 4);
            pesado6.Visible = (unidad == 5);
            pesado7.Visible = (unidad == 6);
            pesado8.Visible = (unidad == 7);
            pesado9.Visible = (unidad == 8);
            pesado10.Visible = (unidad == 9);
            white.Visible = false;
        }

        // ── OCP: descuento desde lista de métodos ────────────────
        private void ComboMetodoPago_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txtDescuento.Enabled = false;
            metodo = ComboMetodoPago.SelectedIndex;
            descuento = (metodo >= 0 && metodo < _metodosPago.Count)
                ? _metodosPago[metodo].ObtenerDescuento() : 0.0;
            txtDescuento.Text = descuento.ToString("F2");
        }

        // ── Registrar ─────────────────────────────────────────────
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtPlacaVehiculo.Text != "" && txtFechaEntrada.Text != "" &&
                txtHorarioEntrada.Text != "" && ComboUnidadMedida.SelectedItem != null &&
                txtTarifa.Text != "" && ComboMetodoPago.SelectedItem != null &&
                txtDescuento.Text != "")
            {
                double tarifaTotal = _calculadora.AplicarDescuento(
                    double.Parse(txtTarifa.Text),
                    double.Parse(txtDescuento.Text));

                _registro.AgregarRegistro(new RegistroPeaje
                {
                    Placa = txtPlacaVehiculo.Text,
                    Fecha = DateTime.Today,
                    Hora = TimeSpan.Parse(txtHorarioEntrada.Text),
                    TipoVehiculo = ComboUnidadMedida.SelectedIndex,
                    Tarifa = double.Parse(txtTarifa.Text),
                    MetodoPago = ComboMetodoPago.SelectedIndex,
                    Descuento = double.Parse(txtDescuento.Text),
                    TarifaTotal = tarifaTotal
                });

                txtPlacaVehiculo.Text = "";
                txtFechaEntrada.Text = "";
                txtHorarioEntrada.Text = "";
                txtPlacaVehiculo.Focus();
            }
            else { MessageBox.Show("Ingrese todos los campos requeridos."); }
        }

        // ── Eliminar ──────────────────────────────────────────────
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem lista in ListPeajes.SelectedItems)
            {
                _registro.EliminarPorPlaca(lista.SubItems[0].Text);
                txtPlacaVehiculo.Text = ""; txtFechaEntrada.Text = "";
                txtHorarioEntrada.Text = ""; ComboUnidadMedida.Text = null;
                txtTarifa.Text = ""; ComboMetodoPago.Text = null;
                txtDescuento.Text = "";
            }
        }

        // ── Modificar ─────────────────────────────────────────────
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (ListPeajes.SelectedItems.Count > 0)
            {
                double tv = double.Parse(txtTarifa.Text);
                double dv = double.Parse(txtDescuento.Text);
                string placa = ListPeajes.SelectedItems[0].SubItems[0].Text;
                _registro.EliminarPorPlaca(placa);
                _registro.AgregarRegistro(new RegistroPeaje
                {
                    Placa = txtPlacaVehiculo.Text,
                    Fecha = DateTime.Today,
                    Hora = TimeSpan.Parse(txtHorarioEntrada.Text),
                    TipoVehiculo = ComboUnidadMedida.SelectedIndex,
                    Tarifa = tv,
                    MetodoPago = ComboMetodoPago.SelectedIndex,
                    Descuento = dv,
                    TarifaTotal = _calculadora.AplicarDescuento(tv, dv)
                });
                MessageBox.Show("El Registro se ha modificado correctamente.");
            }
            else { MessageBox.Show("Seleccione un elemento de la lista para modificar."); }
        }

        // ── Buscar ────────────────────────────────────────────────
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text != "")
            {
                bool enc = _busqueda.ExistePlaca(txtBuscar.Text);
                MessageBox.Show(enc
                    ? "La placa vehicular " + txtBuscar.Text + " se encuentra en el Registro"
                    : "La placa vehicular " + txtBuscar.Text + " no se encuentra en el Registro");
                txtBuscar.Text = ""; txtBuscar.Focus();
            }
            else { MessageBox.Show("Ingrese Placa vehicular a buscar."); }
        }

        // ── Cuenta del día ────────────────────────────────────────
        private void btnCuentadia_Click(object sender, EventArgs e)
            => MessageBox.Show("El ingreso total del dia es: S/" + _calculo.CalcularSumaTotal().ToString("F2"));

        // ── Reportar ──────────────────────────────────────────────
        private void btnReportar_Click(object sender, EventArgs e)
        {
            int can = _calculo.ContarVehiculos();
            MessageBox.Show(can > 1 ? $"Hay {can} vehiculos registrados."
                : can == 1 ? "Hay 1 vehiculo registrado." : "El registro no tiene datos.");
        }

        // ── Limpiar lista ─────────────────────────────────────────
        private void button1_Click(object sender, EventArgs e) => _registro.LimpiarTodos();

        // ── Limpiar campos ────────────────────────────────────────
        private void btnLimpiarEspacio_Click(object sender, EventArgs e)
        {
            txtPlacaVehiculo.Text = ""; txtFechaEntrada.Text = "";
            txtHorarioEntrada.Text = ""; ComboUnidadMedida.Text = null;
            ComboMetodoPago.Text = null; txtTarifa.Text = ""; txtDescuento.Text = "";
        }

        // ── Fecha y hora ──────────────────────────────────────────
        private void btnReporteHyF_Click_1(object sender, EventArgs e)
        {
            txtFechaEntrada.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtHorarioEntrada.Text = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second).ToString();
        }

        // ── Cerrar sesión ─────────────────────────────────────────
        private void btnSESION_Click(object sender, EventArgs e)
        {
            Visible = false;
            FormLogin.Controls["txtUsuario"].Text = "";
            FormLogin.Controls["txtContraseña"].Text = "";
            FormLogin.Show();
        }

        // ── Voucher ───────────────────────────────────────────────
        private void btnVoucher_Click_1(object sender, EventArgs e) { Visible = false; Form5.Show(); }

        // ── Panel Otros ───────────────────────────────────────────
        private void btnVoucher_Cuentas_Click(object sender, EventArgs e)
            => Panelotros.Visible = !Panelotros.Visible;


        // ── INTEGRACIÓN UV: Evento Fecha Entrada ──────────────────
        private void txtFechaEntrada_TextChanged(object sender, EventArgs e)
        {

        }

        // ── Click en lista ────────────────────────────────────────
        private void ListaPeajesClick(object sender, EventArgs e)
        {
            if (ListPeajes.SelectedItems.Count > 0)
            {
                var s = ListPeajes.SelectedItems[0];
                txtPlacaVehiculo.Text = s.SubItems[0].Text;
                txtFechaEntrada.Text = s.SubItems[1].Text;
                txtHorarioEntrada.Text = s.SubItems[2].Text;
                ComboUnidadMedida.Text = s.SubItems[3].Text;
                txtTarifa.Text = s.SubItems[4].Text;
                ComboMetodoPago.Text = s.SubItems[5].Text;
                txtDescuento.Text = s.SubItems[6].Text;
            }
        }

        // ── Timer ─────────────────────────────────────────────────
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblfecha.Text = DateTime.Now.ToLongDateString();
            lblhora.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        // ── Menú animado ──────────────────────────────────────────
        Panel p = new Panel();
        private void btnENTER(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            MenuDesplegable.Controls.Add(p);
            p.BackColor = Color.FromArgb(90, 120, 2);
            p.Size = new Size(374, 5);
            p.Location = new Point(btn.Location.X, btn.Location.Y + 40);
        }
        private void btnLEAVE(object sender, EventArgs e) => MenuDesplegable.Controls.Remove(p);

        // ── Cierre app ────────────────────────────────────────────
        private void Form_Sistema_FormClosing(object sender, FormClosingEventArgs e) => Application.Exit();

        // ── Métodos vacíos sin cambios ────────────────────────────
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void label17_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label20_Click(object sender, EventArgs e) { }
        private void lblhora_Click(object sender, EventArgs e) { }
        private void lblfecha_Click(object sender, EventArgs e) { }
        private void label33_Click(object sender, EventArgs e) { }
        private void pictureBox11_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void btnModUnidadMedida_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void panel1_Paint_1(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void txtHorarioEntrada_TextChanged(object sender, EventArgs e) { }
        private void txtDescuento_TextChanged(object sender, EventArgs e) { }
        private void txtTarifa_TextChanged(object sender, EventArgs e) { }
        private void txtPlacaVehiculo_TextChanged_1(object sender, EventArgs e) => txtPlacaVehiculo.MaxLength = 7;
        private void txtBuscar_TextChanged(object sender, EventArgs e) => txtBuscar.MaxLength = 7;
        private void ListPeajes_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label36_Click(object sender, EventArgs e) { }
        private void txtPlacaVehiculo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e) { }
        private void Tarifas_Enter(object sender, EventArgs e) { }
        private void lblhora_Click_1(object sender, EventArgs e) { }
        private void label36_Click_1(object sender, EventArgs e) { }
        private void backgroundWorker2_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

    }
}