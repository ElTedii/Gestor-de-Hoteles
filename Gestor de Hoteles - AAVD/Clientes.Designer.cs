namespace Gestor_de_Hoteles___AAVD
{
    partial class frmClientes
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
            winPanClientes = new AcrylicUI.Controls.WindowPanel();
            btnRegistrar = new AcrylicUI.Controls.AcrylicButton();
            lblEstadoCivil = new AcrylicUI.Controls.AcrylicLabel();
            cbEstadoCivil = new AcrylicUI.Controls.AcrylicComboBox();
            dateCalendario = new DateTimePicker();
            lblFechaNac = new AcrylicUI.Controls.AcrylicLabel();
            txtCelular = new AcrylicUI.Controls.AcrylicTextBox();
            lblCelular = new AcrylicUI.Controls.AcrylicLabel();
            txtTelefono = new AcrylicUI.Controls.AcrylicTextBox();
            lblTelefono = new AcrylicUI.Controls.AcrylicLabel();
            txtPais = new AcrylicUI.Controls.AcrylicTextBox();
            lblPais = new AcrylicUI.Controls.AcrylicLabel();
            txtEstado = new AcrylicUI.Controls.AcrylicTextBox();
            lblEstado = new AcrylicUI.Controls.AcrylicLabel();
            txtCiudad = new AcrylicUI.Controls.AcrylicTextBox();
            lblCiudad = new AcrylicUI.Controls.AcrylicLabel();
            txtRFC = new AcrylicUI.Controls.AcrylicTextBox();
            lblRFC = new AcrylicUI.Controls.AcrylicLabel();
            lblNombre = new AcrylicUI.Controls.AcrylicLabel();
            lblClientesPrincipal = new AcrylicUI.Controls.AcrylicLabel();
            txtNombre = new AcrylicUI.Controls.AcrylicTextBox();
            btnRegresar = new AcrylicUI.Controls.AcrylicButton();
            winPanClientes.SuspendLayout();
            SuspendLayout();
            // 
            // winPanClientes
            // 
            winPanClientes.Controls.Add(btnRegistrar);
            winPanClientes.Controls.Add(lblEstadoCivil);
            winPanClientes.Controls.Add(cbEstadoCivil);
            winPanClientes.Controls.Add(dateCalendario);
            winPanClientes.Controls.Add(lblFechaNac);
            winPanClientes.Controls.Add(txtCelular);
            winPanClientes.Controls.Add(lblCelular);
            winPanClientes.Controls.Add(txtTelefono);
            winPanClientes.Controls.Add(lblTelefono);
            winPanClientes.Controls.Add(txtPais);
            winPanClientes.Controls.Add(lblPais);
            winPanClientes.Controls.Add(txtEstado);
            winPanClientes.Controls.Add(lblEstado);
            winPanClientes.Controls.Add(txtCiudad);
            winPanClientes.Controls.Add(lblCiudad);
            winPanClientes.Controls.Add(txtRFC);
            winPanClientes.Controls.Add(lblRFC);
            winPanClientes.Controls.Add(lblNombre);
            winPanClientes.Controls.Add(lblClientesPrincipal);
            winPanClientes.Controls.Add(txtNombre);
            winPanClientes.Controls.Add(btnRegresar);
            winPanClientes.Dock = DockStyle.Fill;
            winPanClientes.Icon = null;
            winPanClientes.IsAcrylic = false;
            winPanClientes.Location = new Point(0, 0);
            winPanClientes.Name = "winPanClientes";
            winPanClientes.RoundCorners = false;
            winPanClientes.SectionHeader = null;
            winPanClientes.Size = new Size(422, 422);
            winPanClientes.TabIndex = 0;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Default = false;
            btnRegistrar.Image = null;
            btnRegistrar.ImagePadding = 5;
            btnRegistrar.Location = new Point(247, 378);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Padding = new Padding(5);
            btnRegistrar.Size = new Size(160, 32);
            btnRegistrar.TabIndex = 20;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblEstadoCivil
            // 
            lblEstadoCivil.AutoSize = true;
            lblEstadoCivil.Font = new Font("Verdana", 9F);
            lblEstadoCivil.ForeColor = Color.FromArgb(192, 192, 192);
            lblEstadoCivil.Location = new Point(224, 259);
            lblEstadoCivil.Name = "lblEstadoCivil";
            lblEstadoCivil.Size = new Size(80, 14);
            lblEstadoCivil.TabIndex = 19;
            lblEstadoCivil.Text = "Estado Civil";
            // 
            // cbEstadoCivil
            // 
            cbEstadoCivil.DrawMode = DrawMode.OwnerDrawVariable;
            cbEstadoCivil.Font = new Font("Verdana", 9F);
            cbEstadoCivil.FormattingEnabled = true;
            cbEstadoCivil.Items.AddRange(new object[] { "Soltero", "Casado", "Unión Libre", "Divorciado" });
            cbEstadoCivil.Location = new Point(224, 277);
            cbEstadoCivil.Name = "cbEstadoCivil";
            cbEstadoCivil.Size = new Size(121, 23);
            cbEstadoCivil.TabIndex = 18;
            // 
            // dateCalendario
            // 
            dateCalendario.CalendarMonthBackground = Color.Transparent;
            dateCalendario.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateCalendario.Location = new Point(12, 277);
            dateCalendario.Name = "dateCalendario";
            dateCalendario.Size = new Size(200, 22);
            dateCalendario.TabIndex = 17;
            // 
            // lblFechaNac
            // 
            lblFechaNac.AutoSize = true;
            lblFechaNac.Font = new Font("Verdana", 9F);
            lblFechaNac.ForeColor = Color.FromArgb(192, 192, 192);
            lblFechaNac.Location = new Point(12, 259);
            lblFechaNac.Name = "lblFechaNac";
            lblFechaNac.Size = new Size(137, 14);
            lblFechaNac.TabIndex = 16;
            lblFechaNac.Text = "Fecha de Nacimiento";
            // 
            // txtCelular
            // 
            txtCelular.BackColor = Color.FromArgb(31, 31, 31);
            txtCelular.BorderStyle = BorderStyle.FixedSingle;
            txtCelular.Font = new Font("Verdana", 9F);
            txtCelular.ForeColor = Color.FromArgb(245, 245, 245);
            txtCelular.Location = new Point(118, 218);
            txtCelular.Name = "txtCelular";
            txtCelular.Size = new Size(100, 22);
            txtCelular.TabIndex = 15;
            // 
            // lblCelular
            // 
            lblCelular.AutoSize = true;
            lblCelular.Font = new Font("Verdana", 9F);
            lblCelular.ForeColor = Color.FromArgb(192, 192, 192);
            lblCelular.Location = new Point(118, 200);
            lblCelular.Name = "lblCelular";
            lblCelular.Size = new Size(51, 14);
            lblCelular.TabIndex = 14;
            lblCelular.Text = "Celular";
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.FromArgb(31, 31, 31);
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Verdana", 9F);
            txtTelefono.ForeColor = Color.FromArgb(245, 245, 245);
            txtTelefono.Location = new Point(12, 218);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(100, 22);
            txtTelefono.TabIndex = 13;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Verdana", 9F);
            lblTelefono.ForeColor = Color.FromArgb(192, 192, 192);
            lblTelefono.Location = new Point(12, 200);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(60, 14);
            lblTelefono.TabIndex = 12;
            lblTelefono.Text = "Teléfono";
            // 
            // txtPais
            // 
            txtPais.BackColor = Color.FromArgb(31, 31, 31);
            txtPais.BorderStyle = BorderStyle.FixedSingle;
            txtPais.Font = new Font("Verdana", 9F);
            txtPais.ForeColor = Color.FromArgb(245, 245, 245);
            txtPais.Location = new Point(224, 159);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 22);
            txtPais.TabIndex = 11;
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.Font = new Font("Verdana", 9F);
            lblPais.ForeColor = Color.FromArgb(192, 192, 192);
            lblPais.Location = new Point(224, 141);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(33, 14);
            lblPais.TabIndex = 10;
            lblPais.Text = "País";
            // 
            // txtEstado
            // 
            txtEstado.BackColor = Color.FromArgb(31, 31, 31);
            txtEstado.BorderStyle = BorderStyle.FixedSingle;
            txtEstado.Font = new Font("Verdana", 9F);
            txtEstado.ForeColor = Color.FromArgb(245, 245, 245);
            txtEstado.Location = new Point(118, 159);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(100, 22);
            txtEstado.TabIndex = 9;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Verdana", 9F);
            lblEstado.ForeColor = Color.FromArgb(192, 192, 192);
            lblEstado.Location = new Point(118, 141);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(51, 14);
            lblEstado.TabIndex = 8;
            lblEstado.Text = "Estado";
            // 
            // txtCiudad
            // 
            txtCiudad.BackColor = Color.FromArgb(31, 31, 31);
            txtCiudad.BorderStyle = BorderStyle.FixedSingle;
            txtCiudad.Font = new Font("Verdana", 9F);
            txtCiudad.ForeColor = Color.FromArgb(245, 245, 245);
            txtCiudad.Location = new Point(12, 159);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.Size = new Size(100, 22);
            txtCiudad.TabIndex = 7;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.Font = new Font("Verdana", 9F);
            lblCiudad.ForeColor = Color.FromArgb(192, 192, 192);
            lblCiudad.Location = new Point(12, 141);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(51, 14);
            lblCiudad.TabIndex = 6;
            lblCiudad.Text = "Ciudad";
            // 
            // txtRFC
            // 
            txtRFC.BackColor = Color.FromArgb(31, 31, 31);
            txtRFC.BorderStyle = BorderStyle.FixedSingle;
            txtRFC.Font = new Font("Verdana", 9F);
            txtRFC.ForeColor = Color.FromArgb(245, 245, 245);
            txtRFC.Location = new Point(269, 100);
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(138, 22);
            txtRFC.TabIndex = 5;
            // 
            // lblRFC
            // 
            lblRFC.AutoSize = true;
            lblRFC.Font = new Font("Verdana", 9F);
            lblRFC.ForeColor = Color.FromArgb(192, 192, 192);
            lblRFC.Location = new Point(269, 82);
            lblRFC.Name = "lblRFC";
            lblRFC.Size = new Size(31, 14);
            lblRFC.TabIndex = 4;
            lblRFC.Text = "RFC";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Verdana", 9F);
            lblNombre.ForeColor = Color.FromArgb(192, 192, 192);
            lblNombre.Location = new Point(12, 82);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(120, 14);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre Completo";
            // 
            // lblClientesPrincipal
            // 
            lblClientesPrincipal.AutoSize = true;
            lblClientesPrincipal.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientesPrincipal.ForeColor = Color.FromArgb(192, 192, 192);
            lblClientesPrincipal.Location = new Point(12, 48);
            lblClientesPrincipal.Name = "lblClientesPrincipal";
            lblClientesPrincipal.Size = new Size(251, 18);
            lblClientesPrincipal.TabIndex = 2;
            lblClientesPrincipal.Text = "Ingresa los datos del cliente:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(31, 31, 31);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Verdana", 9F);
            txtNombre.ForeColor = Color.FromArgb(245, 245, 245);
            txtNombre.Location = new Point(12, 100);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(251, 22);
            txtNombre.TabIndex = 1;
            // 
            // btnRegresar
            // 
            btnRegresar.Default = false;
            btnRegresar.Font = new Font("Verdana", 9F);
            btnRegresar.Image = null;
            btnRegresar.ImagePadding = 5;
            btnRegresar.Location = new Point(12, 378);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Padding = new Padding(5);
            btnRegresar.Size = new Size(160, 32);
            btnRegresar.TabIndex = 0;
            btnRegresar.Text = "Atras";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // frmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(422, 422);
            Controls.Add(winPanClientes);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(0, 0);
            Name = "frmClientes";
            Text = "Clientes";
            winPanClientes.ResumeLayout(false);
            winPanClientes.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AcrylicUI.Controls.WindowPanel winPanClientes;
        private AcrylicUI.Controls.AcrylicButton btnRegresar;
        private AcrylicUI.Controls.AcrylicLabel lblClientesPrincipal;
        private AcrylicUI.Controls.AcrylicTextBox txtNombre;
        private AcrylicUI.Controls.AcrylicLabel lblNombre;
        private AcrylicUI.Controls.AcrylicTextBox txtCiudad;
        private AcrylicUI.Controls.AcrylicLabel lblCiudad;
        private AcrylicUI.Controls.AcrylicTextBox txtRFC;
        private AcrylicUI.Controls.AcrylicLabel lblRFC;
        private AcrylicUI.Controls.AcrylicTextBox txtEstado;
        private AcrylicUI.Controls.AcrylicLabel lblEstado;
        private AcrylicUI.Controls.AcrylicLabel lblFechaNac;
        private AcrylicUI.Controls.AcrylicTextBox txtCelular;
        private AcrylicUI.Controls.AcrylicLabel lblCelular;
        private AcrylicUI.Controls.AcrylicTextBox txtTelefono;
        private AcrylicUI.Controls.AcrylicLabel lblTelefono;
        private AcrylicUI.Controls.AcrylicTextBox txtPais;
        private AcrylicUI.Controls.AcrylicLabel lblPais;
        private AcrylicUI.Controls.AcrylicLabel lblEstadoCivil;
        private AcrylicUI.Controls.AcrylicComboBox cbEstadoCivil;
        private DateTimePicker dateCalendario;
        private AcrylicUI.Controls.AcrylicButton btnRegistrar;
    }
}