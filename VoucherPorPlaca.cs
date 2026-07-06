using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using System.Collections;
using Proyecto_EDD.SOLID;


namespace Proyecto_EDD
{
    public partial class VoucherPorPlaca : Form
    {
        Form_Sistema Form2;

        public VoucherPorPlaca(Form_Sistema form5)
        {
            InitializeComponent();
            Form2 = form5;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        private void MenuSalida_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }

        private void btnSESION_Click(object sender, EventArgs e)
        {
            Visible = false;
            Form2.Show();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        System.Windows.Forms.Panel p = new System.Windows.Forms.Panel();
        private void btnENTER(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = sender as System.Windows.Forms.Button;
            MenuSalida.Controls.Add(p);
            p.BackColor = System.Drawing.Color.FromArgb(90, 120, 2);
            p.Size = new System.Drawing.Size(250, 5);
            p.Location = new System.Drawing.Point(btn.Location.X, btn.Location.Y + 40);
        }
        private void btnLEAVE(object sender, EventArgs e)
        {
            MenuSalida.Controls.Remove(p);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        private void VoucherPorPlaca_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        private void ListPeajesVoucher_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ListPeajesVoucher.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = ListPeajesVoucher.SelectedItems[0];
                txtPlacaVehicularVoucher.Text = selectedItem.SubItems[0].Text;
                txtFechaVou.Text = selectedItem.SubItems[2].Text;
                txtHoraVou.Text = selectedItem.SubItems[3].Text;
                txtUnidaddedmedidaVoucher.Text = selectedItem.SubItems[3].Text;
                txtTarifaVoucher.Text = selectedItem.SubItems[4].Text;
                txtmetodopagovoucher.Text = selectedItem.SubItems[5].Text;
                txtDescVoucher.Text = selectedItem.SubItems[6].Text;
                txtTarifatotalvou.Text = selectedItem.SubItems[7].Text;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        private void btnTraer_Click(object sender, EventArgs e)
        {
            ListPeajesVoucher.Items.Clear();
            foreach (ListViewItem item in Form2.ListPeajes.Items)
                ListPeajesVoucher.Items.Add((ListViewItem)item.Clone());
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            Document document = new Document();
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Archivo PDF|*.pdf";
            dlg.Title = "Guardar como PDF";
            dlg.ShowDialog();

            if (dlg.FileName == "") return;

            try
            {
                // SRP: FormateadorTextoVoucher solo da formato
                // SRP: ConstructorContenidoVoucher solo arma el contenido
                // DIP: ambos se crean aquí (Composition Root local) y se pasan
                var fmt = new FormateadorTextoVoucher(80);
                var contenido = new ConstructorContenidoVoucher(fmt);

                contenido.AgregarEncabezado();
                contenido.AgregarTablaVehiculo();
                contenido.AgregarDetalleVehiculo(
                    txtPlacaVehicularVoucher.Text,
                    txtUnidaddedmedidaVoucher.Text,
                    txtTarifaVoucher.Text
                );
                contenido.AgregarTotales(
                    txtmetodopagovoucher.Text,
                    txtDescVoucher.Text,
                    txtTarifatotalvou.Text
                );

                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Create))
                {
                    PdfWriter writer = PdfWriter.GetInstance(document, fs);
                    document.Open();
                    document.Add(new Paragraph(contenido.Lineas.ToString()));
                    document.Close();
                    writer.Close();
                }

                MessageBox.Show("VOUCHER - CREADO EXITOSAMENTE.", "Guardar como PDF",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar campos
                txtPlacaVehicularVoucher.Text = "";
                txtUnidaddedmedidaVoucher.Text = "";
                txtTarifaVoucher.Text = "";
                txtmetodopagovoucher.Text = "";
                txtDescVoucher.Text = "";
                txtFechaVou.Text = "";
                txtHoraVou.Text = "";
                txtTarifatotalvou.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear el PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////
        private void txtPlacaVehicularVoucher_TextChanged(object sender, EventArgs e)
        {
            txtPlacaVehicularVoucher.MaxLength = 7;
        }
    }
}
