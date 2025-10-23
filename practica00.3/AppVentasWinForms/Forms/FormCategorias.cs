using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Microsoft.Data.SqlClient;
using System;

using System.Windows.Forms;
using AppVentasWinForms.Data;

namespace AppVentasWinForms.Forms
{
    public partial class FormCategorias : Form
    {
        public FormCategorias()
        {
            InitializeComponent();
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.MultiSelect = false;
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            using (var con = Conexion.ObtenerConexion())
            using (var da = new SqlDataAdapter("SELECT CategoriaID, NombreCategoria FROM Categorias ORDER BY CategoriaID DESC", con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                dgvCategorias.DataSource = dt;
            }
        }

        private void Limpiar()
        {
            txtNombreCat.Clear();
            txtNombreCat.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarCategorias();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCat.Text))
            {
                MessageBox.Show("Ingrese un nombre de categoría.");
                return;
            }

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("INSERT INTO Categorias (NombreCategoria) VALUES (@n)", con))
            {
                cmd.Parameters.AddWithValue("@n", txtNombreCat.Text.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Categoría agregada correctamente.");
            CargarCategorias();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una fila para actualizar.");
                return;
            }

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["CategoriaID"].Value);

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE Categorias SET NombreCategoria=@n WHERE CategoriaID=@id", con))
            {
                cmd.Parameters.AddWithValue("@n", txtNombreCat.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Categoría actualizada correctamente.");
            CargarCategorias();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["CategoriaID"].Value);

            if (MessageBox.Show("¿Eliminar categoría seleccionada?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("DELETE FROM Categorias WHERE CategoriaID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Categoría eliminada correctamente.");
            CargarCategorias();
            Limpiar();
        }

        private void dgvCategorias_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow != null)
                txtNombreCat.Text = dgvCategorias.CurrentRow.Cells["NombreCategoria"]?.Value?.ToString();
        }
    }
}

