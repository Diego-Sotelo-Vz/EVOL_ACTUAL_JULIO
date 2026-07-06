namespace Proyecto_EDD
{
    partial class VoucherPorPlaca
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VoucherPorPlaca));
            this.btnSALIDA3 = new System.Windows.Forms.Button();
            this.MenuSalida = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.ListPeajesVoucher = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtHoraVou = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtFechaVou = new System.Windows.Forms.TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.txtTarifatotalvou = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDescVoucher = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUnidaddedmedidaVoucher = new System.Windows.Forms.TextBox();
            this.txtUnidadmEDIDA = new System.Windows.Forms.Label();
            this.txtmetodopagovoucher = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTarifaVoucher = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPlacaVehicularVoucher = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnTraer = new System.Windows.Forms.Button();
            this.MenuSalida.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSALIDA3
            // 
            this.btnSALIDA3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnSALIDA3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSALIDA3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSALIDA3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSALIDA3.ForeColor = System.Drawing.Color.White;
            this.btnSALIDA3.Image = global::Proyecto_EDD.Properties.Resources.pngegg__4___1_;
            this.btnSALIDA3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSALIDA3.Location = new System.Drawing.Point(30, 31);
            this.btnSALIDA3.Name = "btnSALIDA3";
            this.btnSALIDA3.Size = new System.Drawing.Size(250, 40);
            this.btnSALIDA3.TabIndex = 70;
            this.btnSALIDA3.Text = "Retroceder";
            this.btnSALIDA3.UseVisualStyleBackColor = false;
            this.btnSALIDA3.Click += new System.EventHandler(this.btnSESION_Click);
            this.btnSALIDA3.MouseEnter += new System.EventHandler(this.btnENTER);
            this.btnSALIDA3.MouseLeave += new System.EventHandler(this.btnLEAVE);
            // 
            // MenuSalida
            // 
            this.MenuSalida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.MenuSalida.Controls.Add(this.label2);
            this.MenuSalida.Controls.Add(this.btnSALIDA3);
            this.MenuSalida.Dock = System.Windows.Forms.DockStyle.Top;
            this.MenuSalida.Location = new System.Drawing.Point(0, 0);
            this.MenuSalida.Name = "MenuSalida";
            this.MenuSalida.Size = new System.Drawing.Size(1339, 100);
            this.MenuSalida.TabIndex = 3;
            this.MenuSalida.Paint += new System.Windows.Forms.PaintEventHandler(this.MenuSalida_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(330, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(598, 42);
            this.label2.TabIndex = 73;
            this.label2.Text = "IMPRIMIR VOUCHER - CLIENTE";
            // 
            // ListPeajesVoucher
            // 
            this.ListPeajesVoucher.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ListPeajesVoucher.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.ListPeajesVoucher.GridLines = true;
            this.ListPeajesVoucher.HideSelection = false;
            this.ListPeajesVoucher.Location = new System.Drawing.Point(12, 232);
            this.ListPeajesVoucher.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ListPeajesVoucher.Name = "ListPeajesVoucher";
            this.ListPeajesVoucher.Size = new System.Drawing.Size(966, 318);
            this.ListPeajesVoucher.TabIndex = 10;
            this.ListPeajesVoucher.UseCompatibleStateImageBehavior = false;
            this.ListPeajesVoucher.View = System.Windows.Forms.View.Details;
            this.ListPeajesVoucher.SelectedIndexChanged += new System.EventHandler(this.ListPeajesVoucher_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Placa vehicular";
            this.columnHeader1.Width = 126;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Fecha";
            this.columnHeader2.Width = 117;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Horario";
            this.columnHeader3.Width = 94;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Unidad de medida";
            this.columnHeader4.Width = 161;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "S/ Tarifa";
            this.columnHeader5.Width = 86;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Metodo de pago";
            this.columnHeader6.Width = 166;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Descuento %";
            this.columnHeader7.Width = 120;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "S/ T. total";
            this.columnHeader8.Width = 93;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtHoraVou);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtFechaVou);
            this.groupBox1.Controls.Add(this.lbl);
            this.groupBox1.Controls.Add(this.txtTarifatotalvou);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtDescVoucher);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtUnidaddedmedidaVoucher);
            this.groupBox1.Controls.Add(this.txtUnidadmEDIDA);
            this.groupBox1.Controls.Add(this.txtmetodopagovoucher);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTarifaVoucher);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtPlacaVehicularVoucher);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 106);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1285, 97);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Voucher - Cliente";
            // 
            // txtHoraVou
            // 
            this.txtHoraVou.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHoraVou.Location = new System.Drawing.Point(908, 60);
            this.txtHoraVou.Name = "txtHoraVou";
            this.txtHoraVou.Size = new System.Drawing.Size(135, 21);
            this.txtHoraVou.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label8.Location = new System.Drawing.Point(855, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 15);
            this.label8.TabIndex = 15;
            this.label8.Text = "Hora";
            // 
            // txtFechaVou
            // 
            this.txtFechaVou.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFechaVou.Location = new System.Drawing.Point(908, 25);
            this.txtFechaVou.Name = "txtFechaVou";
            this.txtFechaVou.Size = new System.Drawing.Size(135, 21);
            this.txtFechaVou.TabIndex = 14;
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl.Location = new System.Drawing.Point(847, 28);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(46, 15);
            this.lbl.TabIndex = 13;
            this.lbl.Text = "Fecha";
            // 
            // txtTarifatotalvou
            // 
            this.txtTarifatotalvou.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTarifatotalvou.Location = new System.Drawing.Point(1135, 40);
            this.txtTarifatotalvou.Name = "txtTarifatotalvou";
            this.txtTarifatotalvou.Size = new System.Drawing.Size(135, 21);
            this.txtTarifatotalvou.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(1074, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "T. Total";
            // 
            // txtDescVoucher
            // 
            this.txtDescVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescVoucher.Location = new System.Drawing.Point(687, 63);
            this.txtDescVoucher.Name = "txtDescVoucher";
            this.txtDescVoucher.Size = new System.Drawing.Size(135, 21);
            this.txtDescVoucher.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(600, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Descuento";
            // 
            // txtUnidaddedmedidaVoucher
            // 
            this.txtUnidaddedmedidaVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnidaddedmedidaVoucher.Location = new System.Drawing.Point(403, 28);
            this.txtUnidaddedmedidaVoucher.Name = "txtUnidaddedmedidaVoucher";
            this.txtUnidaddedmedidaVoucher.Size = new System.Drawing.Size(135, 21);
            this.txtUnidaddedmedidaVoucher.TabIndex = 8;
            // 
            // txtUnidadmEDIDA
            // 
            this.txtUnidadmEDIDA.AutoSize = true;
            this.txtUnidadmEDIDA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnidadmEDIDA.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtUnidadmEDIDA.Location = new System.Drawing.Point(272, 31);
            this.txtUnidadmEDIDA.Name = "txtUnidadmEDIDA";
            this.txtUnidadmEDIDA.Size = new System.Drawing.Size(125, 15);
            this.txtUnidadmEDIDA.TabIndex = 7;
            this.txtUnidadmEDIDA.Text = "Unidad de medida";
            // 
            // txtmetodopagovoucher
            // 
            this.txtmetodopagovoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmetodopagovoucher.Location = new System.Drawing.Point(687, 28);
            this.txtmetodopagovoucher.Name = "txtmetodopagovoucher";
            this.txtmetodopagovoucher.Size = new System.Drawing.Size(135, 21);
            this.txtmetodopagovoucher.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(564, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Metodo de pago";
            // 
            // txtTarifaVoucher
            // 
            this.txtTarifaVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTarifaVoucher.Location = new System.Drawing.Point(403, 63);
            this.txtTarifaVoucher.Name = "txtTarifaVoucher";
            this.txtTarifaVoucher.Size = new System.Drawing.Size(135, 21);
            this.txtTarifaVoucher.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(353, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tarifa";
            // 
            // txtPlacaVehicularVoucher
            // 
            this.txtPlacaVehicularVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlacaVehicularVoucher.Location = new System.Drawing.Point(120, 44);
            this.txtPlacaVehicularVoucher.Name = "txtPlacaVehicularVoucher";
            this.txtPlacaVehicularVoucher.Size = new System.Drawing.Size(135, 21);
            this.txtPlacaVehicularVoucher.TabIndex = 1;
            this.txtPlacaVehicularVoucher.TextChanged += new System.EventHandler(this.txtPlacaVehicularVoucher_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(7, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Placa Vehicular";
            // 
            // btnImprimir
            // 
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.Location = new System.Drawing.Point(1073, 256);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(184, 125);
            this.btnImprimir.TabIndex = 2;
            this.btnImprimir.Text = "Imprimir Voucher";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnTraer
            // 
            this.btnTraer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTraer.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnTraer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraer.Location = new System.Drawing.Point(1073, 413);
            this.btnTraer.Name = "btnTraer";
            this.btnTraer.Size = new System.Drawing.Size(184, 125);
            this.btnTraer.TabIndex = 3;
            this.btnTraer.Text = "Importar Registro";
            this.btnTraer.UseVisualStyleBackColor = true;
            this.btnTraer.Click += new System.EventHandler(this.btnTraer_Click);
            // 
            // VoucherPorPlaca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(1339, 561);
            this.Controls.Add(this.btnTraer);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ListPeajesVoucher);
            this.Controls.Add(this.MenuSalida);
            this.Controls.Add(this.btnImprimir);
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VoucherPorPlaca";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Imprimir Voucher";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VoucherPorPlaca_FormClosing);
            this.MenuSalida.ResumeLayout(false);
            this.MenuSalida.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel MenuSalida;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.ListView ListPeajesVoucher;
        public System.Windows.Forms.Button btnSALIDA3;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Button btnImprimir;
        public System.Windows.Forms.TextBox txtPlacaVehicularVoucher;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Button btnTraer;
        public System.Windows.Forms.TextBox txtUnidaddedmedidaVoucher;
        private System.Windows.Forms.Label txtUnidadmEDIDA;
        public System.Windows.Forms.TextBox txtmetodopagovoucher;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtTarifaVoucher;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtTarifatotalvou;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox txtDescVoucher;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox txtHoraVou;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox txtFechaVou;
        private System.Windows.Forms.Label lbl;
    }
}