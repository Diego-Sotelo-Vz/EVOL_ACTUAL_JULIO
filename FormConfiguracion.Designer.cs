// ============================================================
// ARCHIVO: FormConfiguracion.Designer.cs
// Diseño visual de la pantalla de configuración de tarifas.
// Este archivo es generado por Visual Studio al crear el form.
// Puedes modificarlo desde el diseñador visual de VS.
// ============================================================

namespace Proyecto_EDD
{
    partial class FormConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        // Controles de la pantalla
        private System.Windows.Forms.Label         lblTitulo;
        private System.Windows.Forms.Label         lblSubtitulo;
        private System.Windows.Forms.Label         lblInstruccion;
        private System.Windows.Forms.DataGridView  dgvTarifas;
        private System.Windows.Forms.Button        btnGuardar;
        private System.Windows.Forms.Button        btnRestaurar;
        private System.Windows.Forms.Button        btnVolver;
        private System.Windows.Forms.Label         lblEstado;
        private System.Windows.Forms.Panel         panelSuperior;
        private System.Windows.Forms.Panel         panelInferior;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo      = new System.Windows.Forms.Label();
            this.lblSubtitulo   = new System.Windows.Forms.Label();
            this.lblInstruccion = new System.Windows.Forms.Label();
            this.dgvTarifas     = new System.Windows.Forms.DataGridView();
            this.btnGuardar     = new System.Windows.Forms.Button();
            this.btnRestaurar   = new System.Windows.Forms.Button();
            this.btnVolver      = new System.Windows.Forms.Button();
            this.lblEstado      = new System.Windows.Forms.Label();
            this.panelSuperior  = new System.Windows.Forms.Panel();
            this.panelInferior  = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTarifas)).BeginInit();
            this.panelSuperior.SuspendLayout();
            this.panelInferior.SuspendLayout();
            this.SuspendLayout();

            // ── panelSuperior ──────────────────────────────────────
            this.panelSuperior.BackColor  = System.Drawing.Color.FromArgb(26, 42, 74);
            this.panelSuperior.Dock       = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Height     = 90;
            this.panelSuperior.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo, this.lblSubtitulo });

            // ── lblTitulo ──────────────────────────────────────────
            this.lblTitulo.Text      = "⚙  CONFIGURACIÓN DE TARIFAS";
            this.lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location  = new System.Drawing.Point(20, 14);
            this.lblTitulo.Size      = new System.Drawing.Size(500, 32);

            // ── lblSubtitulo ───────────────────────────────────────
            this.lblSubtitulo.Text      = "Peaje Vehicular Ambo — Solo Administrador";
            this.lblSubtitulo.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(180, 200, 230);
            this.lblSubtitulo.Location  = new System.Drawing.Point(22, 52);
            this.lblSubtitulo.Size      = new System.Drawing.Size(400, 20);

            // ── lblInstruccion ─────────────────────────────────────
            this.lblInstruccion.Text      = "Haz doble clic en una celda de Tarifa para editarla. Luego presiona Guardar.";
            this.lblInstruccion.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblInstruccion.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblInstruccion.Location  = new System.Drawing.Point(20, 102);
            this.lblInstruccion.Size      = new System.Drawing.Size(560, 20);

            // ── dgvTarifas ─────────────────────────────────────────
            this.dgvTarifas.Location             = new System.Drawing.Point(20, 130);
            this.dgvTarifas.Size                 = new System.Drawing.Size(560, 320);
            this.dgvTarifas.ColumnHeadersHeight  = 36;
            this.dgvTarifas.RowTemplate.Height   = 34;
            this.dgvTarifas.Font                 = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvTarifas.GridColor            = System.Drawing.Color.LightSteelBlue;
            this.dgvTarifas.ColumnHeadersDefaultCellStyle.BackColor  = System.Drawing.Color.FromArgb(26, 42, 74);
            this.dgvTarifas.ColumnHeadersDefaultCellStyle.ForeColor  = System.Drawing.Color.White;
            this.dgvTarifas.ColumnHeadersDefaultCellStyle.Font       = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvTarifas.EnableHeadersVisualStyles = false;
            this.dgvTarifas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTarifas_CellClick);

            // ── panelInferior ──────────────────────────────────────
            this.panelInferior.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.panelInferior.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelInferior.Height    = 60;
            this.panelInferior.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnGuardar, this.btnRestaurar, this.btnVolver, this.lblEstado });

            // ── btnGuardar ─────────────────────────────────────────
            this.btnGuardar.Text      = "💾  Guardar cambios";
            this.btnGuardar.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(26, 42, 74);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Location  = new System.Drawing.Point(12, 12);
            this.btnGuardar.Size      = new System.Drawing.Size(150, 34);
            this.btnGuardar.Click    += new System.EventHandler(this.btnGuardar_Click);

            // ── btnRestaurar ───────────────────────────────────────
            this.btnRestaurar.Text      = "↩  Restaurar defecto";
            this.btnRestaurar.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRestaurar.BackColor = System.Drawing.Color.FromArgb(180, 60, 30);
            this.btnRestaurar.ForeColor = System.Drawing.Color.White;
            this.btnRestaurar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestaurar.Location  = new System.Drawing.Point(174, 12);
            this.btnRestaurar.Size      = new System.Drawing.Size(150, 34);
            this.btnRestaurar.Click    += new System.EventHandler(this.btnRestaurar_Click);

            // ── btnVolver ─────────────────────────────────────────
            this.btnVolver.Text      = "←  Volver";
            this.btnVolver.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Location  = new System.Drawing.Point(336, 12);
            this.btnVolver.Size      = new System.Drawing.Size(100, 34);
            this.btnVolver.Click    += new System.EventHandler(this.btnVolver_Click);

            // ── lblEstado ──────────────────────────────────────────
            this.lblEstado.Text      = "";
            this.lblEstado.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblEstado.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblEstado.Location  = new System.Drawing.Point(448, 20);
            this.lblEstado.Size      = new System.Drawing.Size(320, 20);

            // ── FormConfiguracion ──────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.White;
            this.ClientSize          = new System.Drawing.Size(600, 530);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.Name                = "FormConfiguracion";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Configuración de Tarifas — Sistema de Peaje Ambo";
            this.Load               += new System.EventHandler(this.FormConfiguracion_Load);
            this.FormClosing        += new System.Windows.Forms.FormClosingEventHandler(this.FormConfiguracion_FormClosing);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.panelSuperior,
                this.panelInferior,
                this.lblInstruccion,
                this.dgvTarifas
            });

            ((System.ComponentModel.ISupportInitialize)(this.dgvTarifas)).EndInit();
            this.panelSuperior.ResumeLayout(false);
            this.panelInferior.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
