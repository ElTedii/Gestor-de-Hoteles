namespace Gestor_de_Hoteles___AAVD
{
    partial class frmReportes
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
            winPanReportes = new AcrylicUI.Controls.WindowPanel();
            acrylicDataGridView1 = new AcrylicUI.Controls.AcrylicDataGridView();
            btnAtras = new AcrylicUI.Controls.AcrylicButton();
            winPanReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)acrylicDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // winPanReportes
            // 
            winPanReportes.Controls.Add(btnAtras);
            winPanReportes.Controls.Add(acrylicDataGridView1);
            winPanReportes.Dock = DockStyle.Fill;
            winPanReportes.Icon = null;
            winPanReportes.IsAcrylic = false;
            winPanReportes.Location = new Point(0, 0);
            winPanReportes.Name = "winPanReportes";
            winPanReportes.RoundCorners = false;
            winPanReportes.SectionHeader = null;
            winPanReportes.Size = new Size(800, 450);
            winPanReportes.TabIndex = 0;
            // 
            // acrylicDataGridView1
            // 
            acrylicDataGridView1.ColumnHeadersHeight = 4;
            acrylicDataGridView1.Location = new Point(12, 39);
            acrylicDataGridView1.Name = "acrylicDataGridView1";
            acrylicDataGridView1.RowHeadersWidth = 41;
            acrylicDataGridView1.Size = new Size(776, 363);
            acrylicDataGridView1.TabIndex = 0;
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
            btnAtras.TabIndex = 17;
            btnAtras.Text = "Regresar";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // frmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(winPanReportes);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmReportes";
            Text = "Reportes";
            winPanReportes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)acrylicDataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AcrylicUI.Controls.WindowPanel winPanReportes;
        private AcrylicUI.Controls.AcrylicDataGridView acrylicDataGridView1;
        private AcrylicUI.Controls.AcrylicButton btnAtras;
    }
}