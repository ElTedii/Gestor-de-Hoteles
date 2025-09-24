namespace Gestor_de_Hoteles___AAVD
{
    partial class Carga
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
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            windowPanel1 = new AcrylicUI.Controls.WindowPanel();
            pictureBox1 = new PictureBox();
            windowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // windowPanel1
            // 
            windowPanel1.Controls.Add(pictureBox1);
            windowPanel1.Dock = DockStyle.Fill;
            windowPanel1.Icon = null;
            windowPanel1.IsAcrylic = false;
            windowPanel1.Location = new Point(0, 0);
            windowPanel1.Name = "windowPanel1";
            windowPanel1.RoundCorners = false;
            windowPanel1.SectionHeader = null;
            windowPanel1.Size = new Size(384, 161);
            windowPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Loading_icon;
            pictureBox1.Location = new Point(135, 63);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Carga
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 161);
            Controls.Add(windowPanel1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Carga";
            Text = "Carga";
            Load += Carga_Load;
            windowPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private AcrylicUI.Controls.WindowPanel windowPanel1;
        private PictureBox pictureBox1;
    }
}