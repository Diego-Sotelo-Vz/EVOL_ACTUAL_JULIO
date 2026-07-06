namespace Proyecto_EDD
{
    partial class FormReporteDetallado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTituloReporte = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblTipoVehiculo = new System.Windows.Forms.Label();
            this.cboTipoVehiculo = new System.Windows.Forms.ComboBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.lvReporte = new System.Windows.Forms.ListView();
            this.colPlaca = new System.Windows.Forms.ColumnHeader();
            this.colFecha = new System.Windows.Forms.ColumnHeader();
            this.colHora = new System.Windows.Forms.ColumnHeader();
            this.colTipoVehiculo = new System.Windows.Forms.ColumnHeader();
            this.colMetodoPago = new System.Windows.Forms.ColumnHeader();
            this.colTarifa = new System.Windows.Forms.ColumnHeader();
            this.colDescuento = new System.Windows.Forms.ColumnHeader();
            this.colTotal = new System.Windows.Forms.ColumnHeader();
            this.lblTotalRegistros = new System.Windows.Forms.Label();
            this.lblTotalRecaudado = new System.Windows.Forms.Label();
            this.btnVolver = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlEncabezado
            //
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlEncabezado.Controls.Add(this.lblTituloReporte);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(900, 60);
            this.pnlEncabezado.TabIndex = 0;
            //
            // lblTituloReporte
            //
            this.lblTituloReporte.AutoSize = true;
            this.lblTituloReporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloReporte.ForeColor = System.Drawing.Color.White;
            this.lblTituloReporte.Location = new System.Drawing.Point(20, 15);
            this.lblTituloReporte.Name = "lblTituloReporte";
            this.lblTituloReporte.Size = new System.Drawing.Size(360, 24);
            this.lblTituloReporte.TabIndex = 0;
            this.lblTituloReporte.Text = "Reporte Detallado de Vehículos";
            //
            // lblFecha
            //
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(20, 78);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(49, 17);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha:";
            //
            // dtpFecha
            //
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(23, 98);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(160, 23);
            this.dtpFecha.TabIndex = 2;
            //
            // lblTipoVehiculo
            //
            this.lblTipoVehiculo.AutoSize = true;
            this.lblTipoVehiculo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoVehiculo.Location = new System.Drawing.Point(210, 78);
            this.lblTipoVehiculo.Name = "lblTipoVehiculo";
            this.lblTipoVehiculo.Size = new System.Drawing.Size(122, 17);
            this.lblTipoVehiculo.TabIndex = 3;
            this.lblTipoVehiculo.Text = "Tipo de vehículo:";
            //
            // cboTipoVehiculo
            //
            this.cboTipoVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoVehiculo.FormattingEnabled = true;
            this.cboTipoVehiculo.Location = new System.Drawing.Point(213, 98);
            this.cboTipoVehiculo.Name = "cboTipoVehiculo";
            this.cboTipoVehiculo.Size = new System.Drawing.Size(260, 25);
            this.cboTipoVehiculo.TabIndex = 4;
            //
            // btnGenerar
            //
            this.btnGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerar.ForeColor = System.Drawing.Color.White;
            this.btnGenerar.Location = new System.Drawing.Point(500, 96);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(160, 30);
            this.btnGenerar.TabIndex = 5;
            this.btnGenerar.Text = "Generar Reporte";
            this.btnGenerar.UseVisualStyleBackColor = false;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            //
            // lvReporte
            //
            this.lvReporte.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPlaca,
            this.colFecha,
            this.colHora,
            this.colTipoVehiculo,
            this.colMetodoPago,
            this.colTarifa,
            this.colDescuento,
            this.colTotal});
            this.lvReporte.FullRowSelect = true;
            this.lvReporte.GridLines = true;
            this.lvReporte.HideSelection = false;
            this.lvReporte.Location = new System.Drawing.Point(23, 140);
            this.lvReporte.Name = "lvReporte";
            this.lvReporte.Size = new System.Drawing.Size(854, 320);
            this.lvReporte.TabIndex = 6;
            this.lvReporte.UseCompatibleStateImageBehavior = false;
            this.lvReporte.View = System.Windows.Forms.View.Details;
            //
            // colPlaca
            //
            this.colPlaca.Text = "Placa";
            this.colPlaca.Width = 80;
            //
            // colFecha
            //
            this.colFecha.Text = "Fecha";
            this.colFecha.Width = 90;
            //
            // colHora
            //
            this.colHora.Text = "Hora";
            this.colHora.Width = 80;
            //
            // colTipoVehiculo
            //
            this.colTipoVehiculo.Text = "Tipo de Vehículo";
            this.colTipoVehiculo.Width = 150;
            //
            // colMetodoPago
            //
            this.colMetodoPago.Text = "Método de Pago";
            this.colMetodoPago.Width = 150;
            //
            // colTarifa
            //
            this.colTarifa.Text = "Tarifa";
            this.colTarifa.Width = 80;
            //
            // colDescuento
            //
            this.colDescuento.Text = "Descuento";
            this.colDescuento.Width = 90;
            //
            // colTotal
            //
            this.colTotal.Text = "Total";
            this.colTotal.Width = 80;
            //
            // lblTotalRegistros
            //
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRegistros.Location = new System.Drawing.Point(23, 475);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(160, 17);
            this.lblTotalRegistros.TabIndex = 7;
            this.lblTotalRegistros.Text = "Total de vehículos: 0";
            //
            // lblTotalRecaudado
            //
            this.lblTotalRecaudado.AutoSize = true;
            this.lblTotalRecaudado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRecaudado.Location = new System.Drawing.Point(23, 500);
            this.lblTotalRecaudado.Name = "lblTotalRecaudado";
            this.lblTotalRecaudado.Size = new System.Drawing.Size(180, 17);
            this.lblTotalRecaudado.TabIndex = 8;
            this.lblTotalRecaudado.Text = "Total recaudado: S/ 0.00";
            //
            // btnVolver
            //
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnVolver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.Location = new System.Drawing.Point(717, 490);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(160, 30);
            this.btnVolver.TabIndex = 9;
            this.btnVolver.Text = "Volver al menú";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            //
            // FormReporteDetallado
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.lblTotalRecaudado);
            this.Controls.Add(this.lblTotalRegistros);
            this.Controls.Add(this.lvReporte);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.cboTipoVehiculo);
            this.Controls.Add(this.lblTipoVehiculo);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormReporteDetallado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte Detallado - Peajes";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormReporteDetallado_FormClosing);
            this.Load += new System.EventHandler(this.FormReporteDetallado_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTituloReporte;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblTipoVehiculo;
        private System.Windows.Forms.ComboBox cboTipoVehiculo;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.ListView lvReporte;
        private System.Windows.Forms.ColumnHeader colPlaca;
        private System.Windows.Forms.ColumnHeader colFecha;
        private System.Windows.Forms.ColumnHeader colHora;
        private System.Windows.Forms.ColumnHeader colTipoVehiculo;
        private System.Windows.Forms.ColumnHeader colMetodoPago;
        private System.Windows.Forms.ColumnHeader colTarifa;
        private System.Windows.Forms.ColumnHeader colDescuento;
        private System.Windows.Forms.ColumnHeader colTotal;
        private System.Windows.Forms.Label lblTotalRegistros;
        private System.Windows.Forms.Label lblTotalRecaudado;
        private System.Windows.Forms.Button btnVolver;
    }
}
