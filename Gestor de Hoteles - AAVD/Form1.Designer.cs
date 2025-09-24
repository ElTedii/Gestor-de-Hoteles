namespace Gestor_de_Hoteles___AAVD
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            windowPanel1 = new AcrylicUI.Controls.WindowPanel();
            btnIngresar = new AcrylicUI.Controls.AcrylicButton();
            txtPass = new AcrylicUI.Controls.AcrylicTextBox();
            txtUser = new AcrylicUI.Controls.AcrylicTextBox();
            windowPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // windowPanel1
            // 
            windowPanel1.Controls.Add(btnIngresar);
            windowPanel1.Controls.Add(txtPass);
            windowPanel1.Controls.Add(txtUser);
            windowPanel1.Dock = DockStyle.Fill;
            windowPanel1.Icon = null;
            windowPanel1.IsAcrylic = false;
            windowPanel1.Location = new Point(0, 0);
            windowPanel1.Margin = new Padding(25);
            windowPanel1.Name = "windowPanel1";
            windowPanel1.RoundCorners = false;
            windowPanel1.SectionHeader = null;
            windowPanel1.Size = new Size(334, 311);
            windowPanel1.TabIndex = 0;
            // 
            // btnIngresar
            // 
            btnIngresar.Default = false;
            btnIngresar.Font = new Font("Verdana", 9F);
            btnIngresar.Image = null;
            btnIngresar.ImagePadding = 5;
            btnIngresar.Location = new Point(117, 256);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Padding = new Padding(5);
            btnIngresar.Size = new Size(100, 25);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(31, 31, 31);
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Font = new Font("Verdana", 9F);
            txtPass.ForeColor = Color.FromArgb(245, 245, 245);
            txtPass.Location = new Point(67, 201);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.PlaceholderText = "Contraseña";
            txtPass.Size = new Size(200, 22);
            txtPass.TabIndex = 1;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.FromArgb(31, 31, 31);
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Verdana", 9F);
            txtUser.ForeColor = Color.FromArgb(245, 245, 245);
            txtUser.Location = new Point(67, 146);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Usuario";
            txtUser.Size = new Size(200, 22);
            txtUser.TabIndex = 0;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(334, 311);
            Controls.Add(windowPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(0, 0);
            MaximizeBox = false;
            Name = "frmLogin";
            windowPanel1.ResumeLayout(false);
            windowPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AcrylicUI.Controls.WindowPanel windowPanel1;
        private AcrylicUI.Controls.AcrylicTextBox txtUser;
        private AcrylicUI.Controls.AcrylicTextBox txtPass;
        private AcrylicUI.Controls.AcrylicButton btnIngresar;
    }
}
