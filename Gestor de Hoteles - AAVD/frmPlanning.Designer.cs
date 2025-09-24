namespace Gestor_de_Hoteles___AAVD
{
    partial class frmPlanning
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
            winPanPlanning = new AcrylicUI.Controls.WindowPanel();
            btnAtras = new AcrylicUI.Controls.AcrylicButton();
            btnReservar = new AcrylicUI.Controls.AcrylicButton();
            cbNumHab = new AcrylicUI.Controls.AcrylicComboBox();
            lblNumeroHab = new AcrylicUI.Controls.AcrylicLabel();
            cbCantidad = new AcrylicUI.Controls.AcrylicComboBox();
            lblCantidad = new AcrylicUI.Controls.AcrylicLabel();
            cbTipoHotel = new AcrylicUI.Controls.AcrylicComboBox();
            lblTipoHab = new AcrylicUI.Controls.AcrylicLabel();
            cbHotel = new AcrylicUI.Controls.AcrylicComboBox();
            lblHotel = new AcrylicUI.Controls.AcrylicLabel();
            cbCiudad = new AcrylicUI.Controls.AcrylicComboBox();
            lblCiudad = new AcrylicUI.Controls.AcrylicLabel();
            btnValidar = new AcrylicUI.Controls.AcrylicButton();
            txtRFC = new AcrylicUI.Controls.AcrylicTextBox();
            lblCliente = new AcrylicUI.Controls.AcrylicLabel();
            lblReservacion = new AcrylicUI.Controls.AcrylicLabel();
            winPanPlanning.SuspendLayout();
            SuspendLayout();
            // 
            // winPanPlanning
            // 
            winPanPlanning.Controls.Add(btnAtras);
            winPanPlanning.Controls.Add(btnReservar);
            winPanPlanning.Controls.Add(cbNumHab);
            winPanPlanning.Controls.Add(lblNumeroHab);
            winPanPlanning.Controls.Add(cbCantidad);
            winPanPlanning.Controls.Add(lblCantidad);
            winPanPlanning.Controls.Add(cbTipoHotel);
            winPanPlanning.Controls.Add(lblTipoHab);
            winPanPlanning.Controls.Add(cbHotel);
            winPanPlanning.Controls.Add(lblHotel);
            winPanPlanning.Controls.Add(cbCiudad);
            winPanPlanning.Controls.Add(lblCiudad);
            winPanPlanning.Controls.Add(btnValidar);
            winPanPlanning.Controls.Add(txtRFC);
            winPanPlanning.Controls.Add(lblCliente);
            winPanPlanning.Controls.Add(lblReservacion);
            winPanPlanning.Dock = DockStyle.Fill;
            winPanPlanning.Icon = null;
            winPanPlanning.IsAcrylic = false;
            winPanPlanning.Location = new Point(0, 0);
            winPanPlanning.Name = "winPanPlanning";
            winPanPlanning.RoundCorners = false;
            winPanPlanning.SectionHeader = null;
            winPanPlanning.Size = new Size(414, 450);
            winPanPlanning.TabIndex = 0;
            // 
            // btnAtras
            // 
            btnAtras.Default = false;
            btnAtras.Image = null;
            btnAtras.ImagePadding = 5;
            btnAtras.Location = new Point(12, 406);
            btnAtras.Name = "btnAtras";
            btnAtras.Padding = new Padding(5);
            btnAtras.Size = new Size(160, 32);
            btnAtras.TabIndex = 16;
            btnAtras.Text = "Regresar";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // btnReservar
            // 
            btnReservar.Default = false;
            btnReservar.Image = null;
            btnReservar.ImagePadding = 5;
            btnReservar.Location = new Point(242, 406);
            btnReservar.Name = "btnReservar";
            btnReservar.Padding = new Padding(5);
            btnReservar.Size = new Size(160, 32);
            btnReservar.TabIndex = 15;
            btnReservar.Text = "Realizar Reservación";
            btnReservar.UseVisualStyleBackColor = false;
            //btnReservar.Click += btnReservar_Click;
            // 
            // cbNumHab
            // 
            cbNumHab.DrawMode = DrawMode.OwnerDrawVariable;
            cbNumHab.FormattingEnabled = true;
            cbNumHab.Location = new Point(266, 215);
            cbNumHab.Name = "cbNumHab";
            cbNumHab.Size = new Size(121, 24);
            cbNumHab.TabIndex = 14;
            // 
            // lblNumeroHab
            // 
            lblNumeroHab.AutoSize = true;
            lblNumeroHab.ForeColor = Color.FromArgb(192, 192, 192);
            lblNumeroHab.Location = new Point(266, 197);
            lblNumeroHab.Name = "lblNumeroHab";
            lblNumeroHab.Size = new Size(128, 15);
            lblNumeroHab.TabIndex = 13;
            lblNumeroHab.Text = "Número de Habitación";
            // 
            // cbCantidad
            // 
            cbCantidad.DrawMode = DrawMode.OwnerDrawVariable;
            cbCantidad.FormattingEnabled = true;
            cbCantidad.Location = new Point(139, 215);
            cbCantidad.Name = "cbCantidad";
            cbCantidad.Size = new Size(121, 24);
            cbCantidad.TabIndex = 12;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.ForeColor = Color.FromArgb(192, 192, 192);
            lblCantidad.Location = new Point(139, 197);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(54, 15);
            lblCantidad.TabIndex = 11;
            lblCantidad.Text = "Personas";
            // 
            // cbTipoHotel
            // 
            cbTipoHotel.DrawMode = DrawMode.OwnerDrawVariable;
            cbTipoHotel.FormattingEnabled = true;
            cbTipoHotel.Location = new Point(12, 215);
            cbTipoHotel.Name = "cbTipoHotel";
            cbTipoHotel.Size = new Size(121, 24);
            cbTipoHotel.TabIndex = 10;
            // 
            // lblTipoHab
            // 
            lblTipoHab.AutoSize = true;
            lblTipoHab.ForeColor = Color.FromArgb(192, 192, 192);
            lblTipoHab.Location = new Point(12, 197);
            lblTipoHab.Name = "lblTipoHab";
            lblTipoHab.Size = new Size(107, 15);
            lblTipoHab.TabIndex = 9;
            lblTipoHab.Text = "Tipo de Habitación";
            // 
            // cbHotel
            // 
            cbHotel.DrawMode = DrawMode.OwnerDrawVariable;
            cbHotel.FormattingEnabled = true;
            cbHotel.Location = new Point(139, 155);
            cbHotel.Name = "cbHotel";
            cbHotel.Size = new Size(121, 24);
            cbHotel.TabIndex = 8;
            // 
            // lblHotel
            // 
            lblHotel.AutoSize = true;
            lblHotel.ForeColor = Color.FromArgb(192, 192, 192);
            lblHotel.Location = new Point(139, 137);
            lblHotel.Name = "lblHotel";
            lblHotel.Size = new Size(36, 15);
            lblHotel.TabIndex = 7;
            lblHotel.Text = "Hotel";
            // 
            // cbCiudad
            // 
            cbCiudad.DrawMode = DrawMode.OwnerDrawVariable;
            cbCiudad.FormattingEnabled = true;
            cbCiudad.Location = new Point(12, 155);
            cbCiudad.Name = "cbCiudad";
            cbCiudad.Size = new Size(121, 24);
            cbCiudad.TabIndex = 6;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.ForeColor = Color.FromArgb(192, 192, 192);
            lblCiudad.Location = new Point(12, 137);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(45, 15);
            lblCiudad.TabIndex = 4;
            lblCiudad.Text = "Ciudad";
            // 
            // btnValidar
            // 
            btnValidar.Default = false;
            btnValidar.Image = null;
            btnValidar.ImagePadding = 5;
            btnValidar.Location = new Point(130, 96);
            btnValidar.Name = "btnValidar";
            btnValidar.Padding = new Padding(5);
            btnValidar.Size = new Size(97, 23);
            btnValidar.TabIndex = 3;
            btnValidar.Text = "Validar Cliente";
            btnValidar.UseVisualStyleBackColor = false;
            // 
            // txtRFC
            // 
            txtRFC.BackColor = Color.FromArgb(31, 31, 31);
            txtRFC.BorderStyle = BorderStyle.FixedSingle;
            txtRFC.ForeColor = Color.FromArgb(245, 245, 245);
            txtRFC.Location = new Point(12, 96);
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(100, 23);
            txtRFC.TabIndex = 2;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.ForeColor = Color.FromArgb(192, 192, 192);
            lblCliente.Location = new Point(12, 78);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(76, 15);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente (RFC)";
            // 
            // lblReservacion
            // 
            lblReservacion.AutoSize = true;
            lblReservacion.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReservacion.ForeColor = Color.FromArgb(192, 192, 192);
            lblReservacion.Location = new Point(12, 47);
            lblReservacion.Name = "lblReservacion";
            lblReservacion.Size = new Size(321, 18);
            lblReservacion.TabIndex = 0;
            lblReservacion.Text = "Registra la reservación a continuación";
            // 
            // frmPlanning
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(414, 450);
            Controls.Add(winPanPlanning);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(0, 0);
            Name = "frmPlanning";
            Text = "frmPlanning";
            winPanPlanning.ResumeLayout(false);
            winPanPlanning.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AcrylicUI.Controls.WindowPanel winPanPlanning;
        private AcrylicUI.Controls.AcrylicLabel lblCliente;
        private AcrylicUI.Controls.AcrylicLabel lblReservacion;
        private AcrylicUI.Controls.AcrylicComboBox cbTipoHotel;
        private AcrylicUI.Controls.AcrylicLabel lblTipoHab;
        private AcrylicUI.Controls.AcrylicComboBox cbHotel;
        private AcrylicUI.Controls.AcrylicLabel lblHotel;
        private AcrylicUI.Controls.AcrylicComboBox cbCiudad;
        private AcrylicUI.Controls.AcrylicLabel lblCiudad;
        private AcrylicUI.Controls.AcrylicButton btnValidar;
        private AcrylicUI.Controls.AcrylicTextBox txtRFC;
        private AcrylicUI.Controls.AcrylicComboBox cbNumHab;
        private AcrylicUI.Controls.AcrylicLabel lblNumeroHab;
        private AcrylicUI.Controls.AcrylicComboBox cbCantidad;
        private AcrylicUI.Controls.AcrylicLabel lblCantidad;
        private AcrylicUI.Controls.AcrylicButton btnAtras;
        private AcrylicUI.Controls.AcrylicButton btnReservar;
    }
}