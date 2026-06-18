using System;
using System.Drawing;
using System.Windows.Forms;

namespace ReservaAsientos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox cmbFila;
        private ComboBox cmbAsiento;
        private Button btnReservar;
        private Button btnMostrarMapa;
        private TextBox txtMapa;
        private Label lblInstrucciones;
        private Label lblMapa;
        private ToolTip toolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            cmbFila = new ComboBox();
            cmbAsiento = new ComboBox();
            btnReservar = new Button();
            btnMostrarMapa = new Button();
            txtMapa = new TextBox();
            lblInstrucciones = new Label();
            lblMapa = new Label();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // cmbFila
            // 
            cmbFila.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFila.Items.AddRange(new object[] { "0", "1", "2" });
            cmbFila.Location = new Point(20, 36);
            cmbFila.Name = "cmbFila";
            cmbFila.Size = new Size(70, 28);
            cmbFila.TabIndex = 1;
            toolTip1.SetToolTip(cmbFila, "Seleccione la fila (0..2)");
            cmbFila.SelectedIndexChanged += cmbFila_SelectedIndexChanged;
            // 
            // cmbAsiento
            // 
            cmbAsiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsiento.Items.AddRange(new object[] { "0", "1", "2", "3" });
            cmbAsiento.Location = new Point(112, 36);
            cmbAsiento.Name = "cmbAsiento";
            cmbAsiento.Size = new Size(70, 28);
            cmbAsiento.TabIndex = 2;
            toolTip1.SetToolTip(cmbAsiento, "Seleccione el asiento (0..3)");
            // 
            // btnReservar
            // 
            btnReservar.Location = new Point(204, 36);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(100, 28);
            btnReservar.TabIndex = 3;
            btnReservar.Text = "Reservar";
            toolTip1.SetToolTip(btnReservar, "Marca el asiento como ocupado");
            btnReservar.Click += BtnReservar_Click;
            // 
            // btnMostrarMapa
            // 
            btnMostrarMapa.Location = new Point(310, 36);
            btnMostrarMapa.Name = "btnMostrarMapa";
            btnMostrarMapa.Size = new Size(110, 28);
            btnMostrarMapa.TabIndex = 4;
            btnMostrarMapa.Text = "Mostrar Mapa";
            toolTip1.SetToolTip(btnMostrarMapa, "Actualiza y muestra el mapa de asientos");
            btnMostrarMapa.Click += BtnMostrarMapa_Click;
            // 
            // txtMapa
            // 
            txtMapa.Font = new Font("Consolas", 10F);
            txtMapa.Location = new Point(43, 108);
            txtMapa.Multiline = true;
            txtMapa.Name = "txtMapa";
            txtMapa.ReadOnly = true;
            txtMapa.ScrollBars = ScrollBars.Vertical;
            txtMapa.Size = new Size(400, 240);
            txtMapa.TabIndex = 6;
            toolTip1.SetToolTip(txtMapa, "Visualización del estado de cada asiento");
            // 
            // lblInstrucciones
            // 
            lblInstrucciones.AutoSize = true;
            lblInstrucciones.Font = new Font("Segoe UI", 9F);
            lblInstrucciones.Location = new Point(20, 4);
            lblInstrucciones.Name = "lblInstrucciones";
            lblInstrucciones.Size = new Size(563, 20);
            lblInstrucciones.TabIndex = 0;
            lblInstrucciones.Text = "Seleccione fila y asiento (ej. fila 0, asiento 0). Pulse 'Reservar' para ocupar el asiento.";
            toolTip1.SetToolTip(lblInstrucciones, "El índice de fila va de 0 a 2; el índice de asiento va de 0 a 3.");
            // 
            // lblMapa
            // 
            lblMapa.AutoSize = true;
            lblMapa.Font = new Font("Segoe UI", 9F);
            lblMapa.Location = new Point(20, 85);
            lblMapa.Name = "lblMapa";
            lblMapa.Size = new Size(131, 20);
            lblMapa.TabIndex = 5;
            lblMapa.Text = "Mapa de Asientos:";
            lblMapa.Click += lblMapa_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(605, 379);
            Controls.Add(lblInstrucciones);
            Controls.Add(cmbFila);
            Controls.Add(cmbAsiento);
            Controls.Add(btnReservar);
            Controls.Add(btnMostrarMapa);
            Controls.Add(lblMapa);
            Controls.Add(txtMapa);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reservación Sala - 3x4";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}