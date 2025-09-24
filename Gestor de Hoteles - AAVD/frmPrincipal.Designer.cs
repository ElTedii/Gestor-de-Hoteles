namespace Gestor_de_Hoteles___AAVD
{
    partial class frmPrincipal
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
            winPanPrincipal = new AcrylicUI.Controls.WindowPanel();
            btnLogout = new AcrylicUI.Controls.AcrylicButton();
            btnInformes = new AcrylicUI.Controls.AcrylicButton();
            btnMantenimiento = new AcrylicUI.Controls.AcrylicButton();
            btnAdmin = new AcrylicUI.Controls.AcrylicButton();
            btnRecepcion = new AcrylicUI.Controls.AcrylicButton();
            btnPlanning = new AcrylicUI.Controls.AcrylicButton();
            btnClientes = new AcrylicUI.Controls.AcrylicButton();
            winPanPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // winPanPrincipal
            // 
            winPanPrincipal.Controls.Add(btnLogout);
            winPanPrincipal.Controls.Add(btnInformes);
            winPanPrincipal.Controls.Add(btnMantenimiento);
            winPanPrincipal.Controls.Add(btnAdmin);
            winPanPrincipal.Controls.Add(btnRecepcion);
            winPanPrincipal.Controls.Add(btnPlanning);
            winPanPrincipal.Controls.Add(btnClientes);
            winPanPrincipal.Dock = DockStyle.Fill;
            winPanPrincipal.Font = new Font("Verdana", 9F);
            winPanPrincipal.Icon = null;
            winPanPrincipal.IsAcrylic = false;
            winPanPrincipal.Location = new Point(0, 0);
            winPanPrincipal.Name = "winPanPrincipal";
            winPanPrincipal.RoundCorners = false;
            winPanPrincipal.SectionHeader = null;
            winPanPrincipal.Size = new Size(834, 461);
            winPanPrincipal.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Default = false;
            btnLogout.Font = new Font("Verdana", 9F);
            btnLogout.Image = null;
            btnLogout.ImagePadding = 5;
            btnLogout.Location = new Point(12, 417);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(5);
            btnLogout.Size = new Size(160, 32);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnInformes
            // 
            btnInformes.Default = false;
            btnInformes.Font = new Font("Verdana", 9F);
            btnInformes.Image = null;
            btnInformes.ImagePadding = 5;
            btnInformes.Location = new Point(365, 282);
            btnInformes.Name = "btnInformes";
            btnInformes.Padding = new Padding(5);
            btnInformes.Size = new Size(100, 100);
            btnInformes.TabIndex = 5;
            btnInformes.Text = "Informes";
            btnInformes.UseVisualStyleBackColor = false;
            btnInformes.Click += btnInformes_Click;
            // 
            // btnMantenimiento
            // 
            btnMantenimiento.Default = false;
            btnMantenimiento.Font = new Font("Verdana", 9F);
            btnMantenimiento.Image = null;
            btnMantenimiento.ImagePadding = 5;
            btnMantenimiento.Location = new Point(80, 282);
            btnMantenimiento.Name = "btnMantenimiento";
            btnMantenimiento.Padding = new Padding(5);
            btnMantenimiento.Size = new Size(100, 100);
            btnMantenimiento.TabIndex = 4;
            btnMantenimiento.Text = "Mantenimiento";
            btnMantenimiento.UseVisualStyleBackColor = false;
            btnMantenimiento.Click += btnMantenimiento_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.Default = false;
            btnAdmin.Font = new Font("Verdana", 9F);
            btnAdmin.Image = null;
            btnAdmin.ImagePadding = 5;
            btnAdmin.Location = new Point(651, 282);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Padding = new Padding(5);
            btnAdmin.Size = new Size(100, 100);
            btnAdmin.TabIndex = 3;
            btnAdmin.Text = "Administración";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnRecepcion
            // 
            btnRecepcion.Default = false;
            btnRecepcion.Font = new Font("Verdana", 9F);
            btnRecepcion.Image = null;
            btnRecepcion.ImagePadding = 5;
            btnRecepcion.Location = new Point(651, 80);
            btnRecepcion.Name = "btnRecepcion";
            btnRecepcion.Padding = new Padding(5);
            btnRecepcion.Size = new Size(100, 100);
            btnRecepcion.TabIndex = 2;
            btnRecepcion.Text = "Recepción";
            btnRecepcion.UseVisualStyleBackColor = false;
            btnRecepcion.Click += btnRecepcion_Click;
            // 
            // btnPlanning
            // 
            btnPlanning.Default = false;
            btnPlanning.Font = new Font("Verdana", 9F);
            btnPlanning.Image = null;
            btnPlanning.ImagePadding = 5;
            btnPlanning.Location = new Point(365, 80);
            btnPlanning.Name = "btnPlanning";
            btnPlanning.Padding = new Padding(5);
            btnPlanning.Size = new Size(100, 100);
            btnPlanning.TabIndex = 1;
            btnPlanning.Text = "Planning";
            btnPlanning.UseVisualStyleBackColor = false;
            btnPlanning.Click += btnPlanning_Click;
            // 
            // btnClientes
            // 
            btnClientes.Default = false;
            btnClientes.Font = new Font("Verdana", 9F);
            btnClientes.Image = null;
            btnClientes.ImagePadding = 5;
            btnClientes.Location = new Point(80, 80);
            btnClientes.Name = "btnClientes";
            btnClientes.Padding = new Padding(5);
            btnClientes.Size = new Size(100, 100);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(834, 461);
            Controls.Add(winPanPrincipal);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(0, 0);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            winPanPrincipal.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AcrylicUI.Controls.WindowPanel winPanPrincipal;
        private AcrylicUI.Controls.AcrylicButton btnClientes;
        private AcrylicUI.Controls.AcrylicButton btnMantenimiento;
        private AcrylicUI.Controls.AcrylicButton btnAdmin;
        private AcrylicUI.Controls.AcrylicButton btnRecepcion;
        private AcrylicUI.Controls.AcrylicButton btnPlanning;
        private AcrylicUI.Controls.AcrylicButton btnInformes;
        private AcrylicUI.Controls.AcrylicButton btnLogout;
    }
}