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
    public partial class FormProductos : Form
    {
        public FormProductos()
        {
            InitializeComponent();


            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.MultiSelect = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            CargarCategorias();
            CargarProductos();
        }

        private void CargarCategorias()
        {
            using (var con = Conexion.ObtenerConexion())
            using (var da = new SqlDataAdapter(
                "SELECT CategoriaID, NombreCategoria FROM Categorias ORDER BY NombreCategoria", con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "NombreCategoria";
                cmbCategoria.ValueMember = "CategoriaID";
            }
        }

        private void CargarProductos()
        {
            try
            {
                using (var con = Conexion.ObtenerConexion())
                using (var da = new SqlDataAdapter(
                    @"SELECT p.ProductoID, p.NombreProducto, p.Precio, p.Stock,
                             p.CategoriaID, c.NombreCategoria
                      FROM Productos p
                      INNER JOIN Categorias c ON p.CategoriaID=c.CategoriaID
                      ORDER BY p.ProductoID DESC", con))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    dgvProductos.AutoGenerateColumns = true;
                    dgvProductos.DataSource = null;
                    dgvProductos.Columns.Clear();
                    dgvProductos.DataSource = dt;

                    // Oculta la columna FK (opcional)
                    if (dgvProductos.Columns.Contains("CategoriaID"))
                        dgvProductos.Columns["CategoriaID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos:\n" + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarProductos();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("Nombre requerido."); return; }

            if (!decimal.TryParse(txtPrecio.Text, out var precio))
            { MessageBox.Show("Precio inválido."); return; }

            if (!int.TryParse(txtStock.Text, out var stock))
            { MessageBox.Show("Stock inválido."); return; }

            int categoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO Productos (NombreProducto, Precio, Stock, CategoriaID) VALUES (@n,@p,@s,@c)", con))
            {
                cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@p", precio);
                cmd.Parameters.AddWithValue("@s", stock);
                cmd.Parameters.AddWithValue("@c", categoriaId);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Producto agregado.");
            CargarProductos();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            { MessageBox.Show("Seleccione un producto."); return; }

            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);

            if (!decimal.TryParse(txtPrecio.Text, out var precio))
            { MessageBox.Show("Precio inválido."); return; }

            if (!int.TryParse(txtStock.Text, out var stock))
            { MessageBox.Show("Stock inválido."); return; }

            int categoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE Productos SET NombreProducto=@n, Precio=@p, Stock=@s, CategoriaID=@c WHERE ProductoID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@p", precio);
                cmd.Parameters.AddWithValue("@s", stock);
                cmd.Parameters.AddWithValue("@c", categoriaId);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Producto actualizado.");
            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            { MessageBox.Show("Seleccione un producto."); return; }

            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["ProductoID"].Value);

            if (MessageBox.Show("¿Eliminar producto?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("DELETE FROM Productos WHERE ProductoID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Producto eliminado.");
            CargarProductos();
            Limpiar();
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            txtNombre.Text = dgvProductos.CurrentRow.Cells["NombreProducto"]?.Value?.ToString();
            txtPrecio.Text = dgvProductos.CurrentRow.Cells["Precio"]?.Value?.ToString();
            txtStock.Text = dgvProductos.CurrentRow.Cells["Stock"]?.Value?.ToString();

            if (dgvProductos.CurrentRow.Cells["CategoriaID"].Value != null)
                cmbCategoria.SelectedValue = Convert.ToInt32(dgvProductos.CurrentRow.Cells["CategoriaID"].Value);
        }
    }
}

