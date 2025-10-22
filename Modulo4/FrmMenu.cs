using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modulo4
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void FrmMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form1 loginfom = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (loginfom != null)
            {
                loginfom.Close();
            }

        }

        private void consultarVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConsultar frmConsultar = new FrmConsultar();
            frmConsultar.MdiParent = this;
            frmConsultar.WindowState = FormWindowState.Maximized;
            frmConsultar.Show();
         
        }

        private void registrarEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAgregar frmAgregar = new FrmAgregar();
            frmAgregar.MdiParent = this;
            frmAgregar.WindowState = FormWindowState.Maximized;
            frmAgregar.Show();
        }
    }
}
