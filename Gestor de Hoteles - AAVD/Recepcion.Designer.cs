namespace Gestor_de_Hoteles___AAVD
{
    partial class frmRecepcion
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
            winPanRecepcion = new AcrylicUI.Controls.WindowPanel();
            btnCheckOut = new AcrylicUI.Controls.AcrylicButton();
            dateTimePicker1 = new DateTimePicker();
            acrylicLabel1 = new AcrylicUI.Controls.AcrylicLabel();
            btnAtras = new AcrylicUI.Controls.AcrylicButton();
            btnCheckIn = new AcrylicUI.Controls.AcrylicButton();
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
            lbl = new AcrylicUI.Controls.AcrylicLabel();
            winPanRecepcion.SuspendLayout();
            SuspendLayout();
            // 
            // winPanRecepcion
            // 
            winPanRecepcion.Controls.Add(btnCheckOut);
            winPanRecepcion.Controls.Add(dateTimePicker1);
            winPanRecepcion.Controls.Add(acrylicLabel1);
            winPanRecepcion.Controls.Add(btnAtras);
            winPanRecepcion.Controls.Add(btnCheckIn);
            winPanRecepcion.Controls.Add(cbNumHab);
            winPanRecepcion.Controls.Add(lblNumeroHab);
            winPanRecepcion.Controls.Add(cbCantidad);
            winPanRecepcion.Controls.Add(lblCantidad);
            winPanRecepcion.Controls.Add(cbTipoHotel);
            winPanRecepcion.Controls.Add(lblTipoHab);
            winPanRecepcion.Controls.Add(cbHotel);
            winPanRecepcion.Controls.Add(lblHotel);
            winPanRecepcion.Controls.Add(cbCiudad);
            winPanRecepcion.Controls.Add(lblCiudad);
            winPanRecepcion.Controls.Add(btnValidar);
            winPanRecepcion.Controls.Add(txtRFC);
            winPanRecepcion.Controls.Add(lblCliente);
            winPanRecepcion.Controls.Add(lbl);
            winPanRecepcion.Dock = DockStyle.Fill;
            winPanRecepcion.Icon = null;
            winPanRecepcion.IsAcrylic = false;
            winPanRecepcion.Location = new Point(0, 0);
            winPanRecepcion.Name = "winPanRecepcion";
            winPanRecepcion.RoundCorners = false;
            winPanRecepcion.SectionHeader = null;
            winPanRecepcion.Size = new Size(398, 411);
            winPanRecepcion.TabIndex = 0;
            // 
            // btnCheckOut
            // 
            btnCheckOut.Default = false;
            btnCheckOut.Image = null;
            btnCheckOut.ImagePadding = 5;
            btnCheckOut.Location = new Point(227, 367);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Padding = new Padding(5);
            btnCheckOut.Size = new Size(160, 32);
            btnCheckOut.TabIndex = 35;
            btnCheckOut.Text = "Check Out";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(12, 271);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 34;
            // 
            // acrylicLabel1
            // 
            acrylicLabel1.AutoSize = true;
            acrylicLabel1.ForeColor = Color.FromArgb(192, 192, 192);
            acrylicLabel1.Location = new Point(12, 253);
            acrylicLabel1.Name = "acrylicLabel1";
            acrylicLabel1.Size = new Size(38, 15);
            acrylicLabel1.TabIndex = 33;
            acrylicLabel1.Text = "Fecha";
            // 
            // btnAtras
            // 
            btnAtras.Default = false;
            btnAtras.Image = null;
            btnAtras.ImagePadding = 5;
            btnAtras.Location = new Point(12, 367);
            btnAtras.Name = "btnAtras";
            btnAtras.Padding = new Padding(5);
            btnAtras.Size = new Size(160, 32);
            btnAtras.TabIndex = 32;
            btnAtras.Text = "Regresar";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.Default = false;
            btnCheckIn.Image = null;
            btnCheckIn.ImagePadding = 5;
            btnCheckIn.Location = new Point(227, 329);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Padding = new Padding(5);
            btnCheckIn.Size = new Size(160, 32);
            btnCheckIn.TabIndex = 31;
            btnCheckIn.Text = "Check In";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // cbNumHab
            // 
            cbNumHab.DrawMode = DrawMode.OwnerDrawVariable;
            cbNumHab.FormattingEnabled = true;
            cbNumHab.Location = new Point(266, 214);
            cbNumHab.Name = "cbNumHab";
            cbNumHab.Size = new Size(121, 24);
            cbNumHab.TabIndex = 30;
            // 
            // lblNumeroHab
            // 
            lblNumeroHab.AutoSize = true;
            lblNumeroHab.ForeColor = Color.FromArgb(192, 192, 192);
            lblNumeroHab.Location = new Point(266, 196);
            lblNumeroHab.Name = "lblNumeroHab";
            lblNumeroHab.Size = new Size(128, 15);
            lblNumeroHab.TabIndex = 29;
            lblNumeroHab.Text = "Número de Habitación";
            // 
            // cbCantidad
            // 
            cbCantidad.DrawMode = DrawMode.OwnerDrawVariable;
            cbCantidad.FormattingEnabled = true;
            cbCantidad.Location = new Point(139, 214);
            cbCantidad.Name = "cbCantidad";
            cbCantidad.Size = new Size(121, 24);
            cbCantidad.TabIndex = 28;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.ForeColor = Color.FromArgb(192, 192, 192);
            lblCantidad.Location = new Point(139, 196);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(54, 15);
            lblCantidad.TabIndex = 27;
            lblCantidad.Text = "Personas";
            // 
            // cbTipoHotel
            // 
            cbTipoHotel.DrawMode = DrawMode.OwnerDrawVariable;
            cbTipoHotel.FormattingEnabled = true;
            cbTipoHotel.Location = new Point(12, 214);
            cbTipoHotel.Name = "cbTipoHotel";
            cbTipoHotel.Size = new Size(121, 24);
            cbTipoHotel.TabIndex = 26;
            // 
            // lblTipoHab
            // 
            lblTipoHab.AutoSize = true;
            lblTipoHab.ForeColor = Color.FromArgb(192, 192, 192);
            lblTipoHab.Location = new Point(12, 196);
            lblTipoHab.Name = "lblTipoHab";
            lblTipoHab.Size = new Size(107, 15);
            lblTipoHab.TabIndex = 25;
            lblTipoHab.Text = "Tipo de Habitación";
            // 
            // cbHotel
            // 
            cbHotel.DrawMode = DrawMode.OwnerDrawVariable;
            cbHotel.FormattingEnabled = true;
            cbHotel.Location = new Point(139, 154);
            cbHotel.Name = "cbHotel";
            cbHotel.Size = new Size(121, 24);
            cbHotel.TabIndex = 24;
            // 
            // lblHotel
            // 
            lblHotel.AutoSize = true;
            lblHotel.ForeColor = Color.FromArgb(192, 192, 192);
            lblHotel.Location = new Point(139, 136);
            lblHotel.Name = "lblHotel";
            lblHotel.Size = new Size(36, 15);
            lblHotel.TabIndex = 23;
            lblHotel.Text = "Hotel";
            // 
            // cbCiudad
            // 
            cbCiudad.DrawMode = DrawMode.OwnerDrawVariable;
            cbCiudad.FormattingEnabled = true;
            cbCiudad.Location = new Point(12, 154);
            cbCiudad.Name = "cbCiudad";
            cbCiudad.Size = new Size(121, 24);
            cbCiudad.TabIndex = 22;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.ForeColor = Color.FromArgb(192, 192, 192);
            lblCiudad.Location = new Point(12, 136);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(45, 15);
            lblCiudad.TabIndex = 21;
            lblCiudad.Text = "Ciudad";
            // 
            // btnValidar
            // 
            btnValidar.Default = false;
            btnValidar.Image = null;
            btnValidar.ImagePadding = 5;
            btnValidar.Location = new Point(130, 95);
            btnValidar.Name = "btnValidar";
            btnValidar.Padding = new Padding(5);
            btnValidar.Size = new Size(97, 23);
            btnValidar.TabIndex = 20;
            btnValidar.Text = "Validar Cliente";
            btnValidar.UseVisualStyleBackColor = false;
            // 
            // txtRFC
            // 
            txtRFC.BackColor = Color.FromArgb(31, 31, 31);
            txtRFC.BorderStyle = BorderStyle.FixedSingle;
            txtRFC.ForeColor = Color.FromArgb(245, 245, 245);
            txtRFC.Location = new Point(12, 95);
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(100, 23);
            txtRFC.TabIndex = 19;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.ForeColor = Color.FromArgb(192, 192, 192);
            lblCliente.Location = new Point(12, 77);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(76, 15);
            lblCliente.TabIndex = 18;
            lblCliente.Text = "Cliente (RFC)";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl.ForeColor = Color.FromArgb(192, 192, 192);
            lbl.Location = new Point(12, 46);
            lbl.Name = "lbl";
            lbl.Size = new Size(151, 18);
            lbl.TabIndex = 17;
            lbl.Text = "Realizar Check In";
            // 
            // frmRecepcion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(398, 411);
            Controls.Add(winPanRecepcion);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(0, 0);
            Name = "frmRecepcion";
            Text = "Recepcion";
            winPanRecepcion.ResumeLayout(false);
            winPanRecepcion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AcrylicUI.Controls.WindowPanel winPanRecepcion;
        private AcrylicUI.Controls.AcrylicButton btnAtras;
        private AcrylicUI.Controls.AcrylicButton btnCheckIn;
        private AcrylicUI.Controls.AcrylicComboBox cbNumHab;
        private AcrylicUI.Controls.AcrylicLabel lblNumeroHab;
        private AcrylicUI.Controls.AcrylicComboBox cbCantidad;
        private AcrylicUI.Controls.AcrylicLabel lblCantidad;
        private AcrylicUI.Controls.AcrylicComboBox cbTipoHotel;
        private AcrylicUI.Controls.AcrylicLabel lblTipoHab;
        private AcrylicUI.Controls.AcrylicComboBox cbHotel;
        private AcrylicUI.Controls.AcrylicLabel lblHotel;
        private AcrylicUI.Controls.AcrylicComboBox cbCiudad;
        private AcrylicUI.Controls.AcrylicLabel lblCiudad;
        private AcrylicUI.Controls.AcrylicButton btnValidar;
        private AcrylicUI.Controls.AcrylicTextBox txtRFC;
        private AcrylicUI.Controls.AcrylicLabel lblCliente;
        private AcrylicUI.Controls.AcrylicLabel lbl;
        private AcrylicUI.Controls.AcrylicButton btnCheckOut;
        private DateTimePicker dateTimePicker1;
        private AcrylicUI.Controls.AcrylicLabel acrylicLabel1;
    }
}