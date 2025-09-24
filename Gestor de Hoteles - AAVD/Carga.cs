using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestor_de_Hoteles___AAVD
{
    public partial class Carga : Form
    {
        int N = 0;
        public Carga()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            N++;
            if (N == 50)
            {
                timer1.Enabled = false;
                frmLogin login = new frmLogin();
                this.Hide();
                login.Show();
                this.Close();

            }
        }

        private void Carga_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}