using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modulo4
{
    public partial class FrmAgregar : Form
    {
        public FrmAgregar()
        {
            InitializeComponent();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if(txtNom.Text.Length > 0 && txtApe.Text.Length > 0)
            {
                using (ConexionBD conexion = new ConexionBD())
                {
                    try
                    {
                        conexion.conectar();
                        using (SqlCommand cmd = new SqlCommand("sp_insertarempleado", conexion.getMiConexion()))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("nombre", txtNom.Text);
                            cmd.Parameters.AddWithValue("apellido", txtApe.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Empleado Insertado Correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        /*using (NpgsqlCommand cmd = new NpgsqlCommand("INSERT INTO employees (first_name, last_name) VALUES (@nombre, @apellido)", conexion.getMiConexion()))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("@nombre", txtNom.Text);
                            cmd.Parameters.AddWithValue("@apellido", txtApe.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Empleado Insertado Correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }*/
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error");
                    }
                }
            }
            else
            {
                MessageBox.Show("No deje campos en blanco");
            }
        }

        private void FrmAgregar_Load(object sender, EventArgs e)
        {
            pnlDatos.Left = this.Width / 2 - pnlDatos.Width / 2;
        }
    }
}
