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
    public partial class FormClientes : Form
    {
        public FormClientes()
        {
            InitializeComponent();
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.MultiSelect = false;
            CargarClientes();
        }

        private void CargarClientes()
        {
            using (var con = Conexion.ObtenerConexion())
            using (var da = new SqlDataAdapter(
                "SELECT ClienteID, NombreCompleto, Correo, Telefono, Direccion FROM Clientes ORDER BY ClienteID DESC", con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                dgvClientes.DataSource = dt;
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e) => CargarClientes();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("Nombre es requerido."); return; }

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO Clientes (NombreCompleto, Correo, Telefono, Direccion) VALUES (@n,@c,@t,@d)", con))
            {
                cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@c", (object)txtCorreo.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@t", (object)txtTelefono.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@d", (object)txtDireccion.Text.Trim() ?? DBNull.Value);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Cliente agregado.");
            CargarClientes(); Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            { MessageBox.Show("Seleccione un cliente."); return; }

            int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["ClienteID"].Value);

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE Clientes SET NombreCompleto=@n, Correo=@c, Telefono=@t, Direccion=@d WHERE ClienteID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@c", (object)txtCorreo.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@t", (object)txtTelefono.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@d", (object)txtDireccion.Text.Trim() ?? DBNull.Value);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Cliente actualizado.");
            CargarClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            { MessageBox.Show("Seleccione un cliente."); return; }

            int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["ClienteID"].Value);

            if (MessageBox.Show("¿Eliminar cliente?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            using (var con = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("DELETE FROM Clientes WHERE ClienteID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open(); cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Cliente eliminado.");
            CargarClientes(); Limpiar();
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;
            txtNombre.Text = dgvClientes.CurrentRow.Cells["NombreCompleto"]?.Value?.ToString();
            txtCorreo.Text = dgvClientes.CurrentRow.Cells["Correo"]?.Value?.ToString();
            txtTelefono.Text = dgvClientes.CurrentRow.Cells["Telefono"]?.Value?.ToString();
            txtDireccion.Text = dgvClientes.CurrentRow.Cells["Direccion"]?.Value?.ToString();
        }

        private void Limpiar()
        {
            txtNombre.Clear(); txtCorreo.Clear(); txtTelefono.Clear(); txtDireccion.Clear();
            txtNombre.Focus();
        }
    }
}

