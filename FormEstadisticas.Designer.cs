// ============================================================
// ARCHIVO: FormEstadisticas.Designer.cs
// Diseño visual de la pantalla de estadísticas (gráfico de barras).
// Este archivo es generado por Visual Studio al crear el form.
// Puedes modificarlo desde el diseñador visual de VS.
// ============================================================

namespace Proyecto_EDD
{
    partial class FormEstadisticas
    {
        private System.ComponentModel.IContainer components = null;

        // Controles de la pantalla
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelInferior;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVehiculos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();

            this.lblTitulo      = new System.Windows.Forms.Label();
            this.lblSubtitulo   = new System.Windows.Forms.Label();
            this.lblTotal       = new System.Windows.Forms.Label();
            this.btnActualizar  = new System.Windows.Forms.Button();
            this.btnVolver      = new System.Windows.Forms.Button();
            this.panelSuperior  = new System.Windows.Forms.Panel();
            this.panelInferior  = new System.Windows.Forms.Panel();
            this.chartVehiculos = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)(this.chartVehiculos)).BeginInit();
            this.panelSuperior.SuspendLayout();
            this.panelInferior.SuspendLayout();
            this.SuspendLayout();

            // ── panelSuperior ──────────────────────────────────────
            this.panelSuperior.BackColor  = System.Drawing.Color.FromArgb(26, 42, 74);
            this.panelSuperior.Dock       = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Height     = 80;
            this.panelSuperior.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo, this.lblSubtitulo });

            // ── lblTitulo ──────────────────────────────────────────
            this.lblTitulo.Text      = "📊  ESTADÍSTICAS DEL DÍA";
            this.lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location  = new System.Drawing.Point(20, 12);
            this.lblTitulo.Size      = new System.Drawing.Size(500, 32);

            // ── lblSubtitulo ───────────────────────────────────────
            this.lblSubtitulo.Text      = "Vehículos registrados hoy, por tipo — Peaje Vehicular Ambo";
            this.lblSubtitulo.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(180, 200, 230);
            this.lblSubtitulo.Location  = new System.Drawing.Point(22, 48);
            this.lblSubtitulo.Size      = new System.Drawing.Size(500, 20);

            // ── chartVehiculos ──────────────────────────────────────
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.BackColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.chartVehiculos.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartVehiculos.Legends.Add(legend1);
            this.chartVehiculos.Location = new System.Drawing.Point(20, 96);
            this.chartVehiculos.Name = "chartVehiculos";
            this.chartVehiculos.Size = new System.Drawing.Size(660, 380);
            this.chartVehiculos.TabIndex = 0;
            this.chartVehiculos.Text = "chartVehiculos";
            this.chartVehiculos.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.BrightPastel;

            // ── panelInferior ──────────────────────────────────────
            this.panelInferior.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.panelInferior.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelInferior.Height    = 60;
            this.panelInferior.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnActualizar, this.btnVolver, this.lblTotal });

            // ── btnActualizar ───────────────────────────────────────
            this.btnActualizar.Text      = "🔄  Actualizar";
            this.btnActualizar.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(26, 42, 74);
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Location  = new System.Drawing.Point(12, 12);
            this.btnActualizar.Size      = new System.Drawing.Size(130, 34);
            this.btnActualizar.Click    += new System.EventHandler(this.btnActualizar_Click);

            // ── btnVolver ───────────────────────────────────────────
            this.btnVolver.Text      = "←  Volver";
            this.btnVolver.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Location  = new System.Drawing.Point(154, 12);
            this.btnVolver.Size      = new System.Drawing.Size(100, 34);
            this.btnVolver.Click    += new System.EventHandler(this.btnVolver_Click);

            // ── lblTotal ────────────────────────────────────────────
            this.lblTotal.Text      = "";
            this.lblTotal.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(26, 42, 74);
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotal.Location  = new System.Drawing.Point(310, 18);
            this.lblTotal.Size      = new System.Drawing.Size(380, 24);

            // ── FormEstadisticas ────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.White;
            this.ClientSize          = new System.Drawing.Size(700, 536);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.Name                = "FormEstadisticas";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Estadísticas del Día — Sistema de Peaje Ambo";
            this.Load                += new System.EventHandler(this.FormEstadisticas_Load);
            this.FormClosing         += new System.Windows.Forms.FormClosingEventHandler(this.FormEstadisticas_FormClosing);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.panelSuperior,
                this.panelInferior,
                this.chartVehiculos
            });

            ((System.ComponentModel.ISupportInitialize)(this.chartVehiculos)).EndInit();
            this.panelSuperior.ResumeLayout(false);
            this.panelInferior.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
