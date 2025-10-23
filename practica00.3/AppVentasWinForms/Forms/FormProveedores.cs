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
    public partial class FormProveedores : Form
    {
        public FormProveedores()
        {
            InitializeComponent();
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.MultiSelect = false;
            CargarProveedores();
        }

        private void CargarProveedores()
        {
            try
            {
                using (var con = Conexion.ObtenerConexion())
                using (var da = new SqlDataAdapter(
                    "SELECT ProveedorID, NombreProveedor, Telefono, Correo, Direccion FROM Proveedores ORDER BY ProveedorID DESC", con))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    // 🔧 aseguramos que genere columnas automáticamente
                    dgvProveedores.AutoGenerateColumns = true;

                    // 🔧 limpiamos columnas previas si las hay
                    dgvProveedores.DataSource = null;
                    dgvProveedores.Columns.Clear();

                    // ✅ asignamos los datos
                    dgvProveedores.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores:\n" + ex.Message);
            }
        }


        private void Limpiar()
        {
            txtNombreProv.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtNombreProv.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarProveedores();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreProv.Text))
            { MessageBox.Show("El nombre del proveedor es requerido."); return; }

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO Proveedores (NombreProveedor, Telefono, Correo, Direccion) VALUES (@n,@t,@c,@d)", con))
            {
                cmd.Parameters.AddWithValue("@n", txtNombreProv.Text.Trim());
                cmd.Parameters.AddWithValue("@t", (object)txtTelefono.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@c", (object)txtCorreo.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@d", (object)txtDireccion.Text.Trim() ?? DBNull.Value);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Proveedor agregado.");
            CargarProveedores();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null)
            { MessageBox.Show("Seleccione un proveedor."); return; }

            int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["ProveedorID"].Value);

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE Proveedores SET NombreProveedor=@n, Telefono=@t, Correo=@c, Direccion=@d WHERE ProveedorID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@n", txtNombreProv.Text.Trim());
                cmd.Parameters.AddWithValue("@t", (object)txtTelefono.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@c", (object)txtCorreo.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@d", (object)txtDireccion.Text.Trim() ?? DBNull.Value);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Proveedor actualizado.");
            CargarProveedores();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null)
            { MessageBox.Show("Seleccione un proveedor."); return; }

            int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["ProveedorID"].Value);

            if (MessageBox.Show("¿Eliminar proveedor seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("DELETE FROM Proveedores WHERE ProveedorID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Proveedor eliminado.");
            CargarProveedores();
            Limpiar();
        }

        private void dgvProveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null) return;
            txtNombreProv.Text = dgvProveedores.CurrentRow.Cells["NombreProveedor"]?.Value?.ToString();
            txtTelefono.Text = dgvProveedores.CurrentRow.Cells["Telefono"]?.Value?.ToString();
            txtCorreo.Text = dgvProveedores.CurrentRow.Cells["Correo"]?.Value?.ToString();
            txtDireccion.Text = dgvProveedores.CurrentRow.Cells["Direccion"]?.Value?.ToString();
        }
    }
}
