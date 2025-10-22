using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Modulo4
{
    public partial class FrmConsultar : Form
    {
        public FrmConsultar()
        {
            InitializeComponent();
        }

        private void FrmConsultar_Load(object sender, EventArgs e)
        {
            pnlDatos.Left = this.Width / 2 - pnlDatos.Width / 2;
            dgvVentas.Left = this.Width / 2 - dgvVentas.Width / 2;
            NpgsqlDataAdapter dataAdapter;
            DataTable dt = new DataTable();
            using (ConexionBD conexion = new ConexionBD())
            {
                conexion.conectar();
                if(conexion.getMiConexion().State==ConnectionState.Open)
                {
                    try
                    {
                        string sql = "select employee_id, concat(first_name,' ',last_name) as nombre from employees";
                        dataAdapter = new NpgsqlDataAdapter(sql, conexion.getMiConexion());
                        dataAdapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            cboEmpleados.DataSource = dt;
                            cboEmpleados.ValueMember = "employee_id";
                            cboEmpleados.DisplayMember = "nombre";
                        }
                        else
                        {
                            MessageBox.Show("No se encontraron datos");
                        }

                    }
                    catch (NpgsqlException ex)
                    {
                        
                        MessageBox.Show("Error al consultar la Base Datos");   
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error de Conexion");
                    }
                }
            }

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            using (ConexionBD conexion = new ConexionBD())
            {
                try
                {
                    conexion.conectar();
                    string query = "select * from fn_ordenesatendidas (@idEmpleado)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conexion.getMiConexion()))
                    {
                        cmd.Parameters.AddWithValue("idEmpleado", cboEmpleados.SelectedValue);
                        using (NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(cmd))
                        {
                            dataAdapter.Fill(dt);
                            if (dt.Rows.Count > 0)
                            {
                                dgvVentas.DataSource = dt;
                                dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                                Size preferredSize = dgvVentas.GetPreferredSize(new Size(0, 0));
                                dgvVentas.Width = preferredSize.Width;
                                dgvVentas.Left = this.Width / 2 - dgvVentas.Width / 2;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error");
                }
            }
        }
    }
}
