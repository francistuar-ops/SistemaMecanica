using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaMecanica
{
    public partial class Form1 : Form
    {
        // 📌 PON AQUÍ TU CONTRASEÑA REAL DE MySQL
        string conexion = "server=127.0.0.1;database=mecanica;user=root;password=TU_CONTRASEÑA;SslMode=None;";

        public Form1()
        {
            InitializeComponent();
            CargarClientes();
        }

        // 📋 CARGAR LISTA DE CLIENTES
        private void CargarClientes()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(conexion))
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT id_cliente, nombre, telefono, direccion FROM clientes", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvClientes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ➕ AGREGAR CLIENTE
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }
            try
            {
                using (MySqlConnection con = new MySqlConnection(conexion))
                {
                    con.Open();
                    string sql = "INSERT INTO clientes (nombre, telefono, direccion) VALUES (@nom, @tel, @dir)";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@tel", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@dir", txtDireccion.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente guardado ✅");
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // ✏️ MODIFICAR CLIENTE
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["id_cliente"].Value);
            try
            {
                using (MySqlConnection con = new MySqlConnection(conexion))
                {
                    con.Open();
                    string sql = "UPDATE clientes SET nombre=@nom, telefono=@tel, direccion=@dir WHERE id_cliente=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@tel", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@dir", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente actualizado ✅");
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // 🗑️ ELIMINAR CLIENTE
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) return;
            if (MessageBox.Show("¿Eliminar?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["id_cliente"].Value);
            try
            {
                using (MySqlConnection con = new MySqlConnection(conexion))
                {
                    con.Open();
                    string sql = "DELETE FROM clientes WHERE id_cliente=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente eliminado ✅");
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // 🧹 LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdCliente.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        // 📝 AL SELECCIONAR FILA
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtIdCliente.Text = dgvClientes.Rows[e.RowIndex].Cells["id_cliente"].Value.ToString();
                txtNombre.Text = dgvClientes.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                txtTelefono.Text = dgvClientes.Rows[e.RowIndex].Cells["telefono"].Value.ToString();
                txtDireccion.Text = dgvClientes.Rows[e.RowIndex].Cells["direccion"].Value.ToString();
            }
        }

        // 🚗 BOTÓN PARA IR A VEHÍCULOS
        private void btnIrVehiculos_Click(object sender, EventArgs e)
        {
            FormVehiculos f = new FormVehiculos();
            f.ShowDialog();
        }
    }
}