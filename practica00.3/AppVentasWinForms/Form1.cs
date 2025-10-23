using Microsoft.Data.SqlClient;
using AppVentasWinForms.Data;
using System;
using System.Windows.Forms;

namespace AppVentasWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    MessageBox.Show("Conexión exitosa a AppVentas_DB",
                                    "Conexión",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }


        private void btnCategorias_Click(object sender, EventArgs e)
        {
            var f = new Forms.FormCategorias();
            f.ShowDialog();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            new Forms.FormProveedores().ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            new Forms.FormProductos().ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new Forms.FormClientes().ShowDialog();
        }

    }
}

