using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaMecanica
{
    public partial class FormVehiculos : Form
    {
        // ⚠️ PON AQUÍ TU CONTRASEÑA DE MySQL
        private readonly string cadenaConexion = "server=127.0.0.1;database=mecanica;user=root;password=TU_CONTRASEÑA;SslMode=None;";

        private TextBox txtIdVehiculo, txtPlaca, txtMarca, txtModelo, txtAnio;
        private ComboBox cboCliente;
        private DataGridView dgvVehiculos;

        public FormVehiculos()
        {
            InitializeComponent();
            DiseñarFormulario();
            CargarListaClientes();
            CargarListaVehiculos();
        }

        private void DiseñarFormulario()
        {
            Size = new Size(650, 520);
            Text = "Gestión de Vehículos";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Placa:", Location = new Point(25, 25), AutoSize = true });
            Controls.Add(new Label { Text = "Marca:", Location = new Point(25, 60), AutoSize = true });
            Controls.Add(new Label { Text = "Modelo:", Location = new Point(25, 95), AutoSize = true });
            Controls.Add(new Label { Text = "Año:", Location = new Point(25, 130), AutoSize = true });
            Controls.Add(new Label { Text = "Cliente:", Location = new Point(25, 165), AutoSize = true });

            txtIdVehiculo = new TextBox { Location = new Point(520, 25), Size = new Size(80, 25), ReadOnly = true, Visible = false };
            txtPlaca = new TextBox { Location = new Point(100, 22), Size = new Size(200, 25), CharacterCasing = CharacterCasing.Upper };
            txtMarca = new TextBox { Location = new Point(100, 58), Size = new Size(200, 25) };
            txtModelo = new TextBox { Location = new Point(100, 93), Size = new Size(200, 25) };
            txtAnio = new TextBox { Location = new Point(100, 128), Size = new Size(200, 25) };

            cboCliente = new ComboBox { Location = new Point(100, 163), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            Controls.AddRange(new Control[] { txtIdVehiculo, txtPlaca, txtMarca, txtModelo, txtAnio, cboCliente });

            Button btnAgregar = new Button { Text = "Agregar", Location = new Point(330, 22), Size = new Size(110, 30), BackColor = Color.LightGreen };
            btnAgregar.Click += (s, e) => AgregarVehiculo();

            Button btnModificar = new Button { Text = "Modificar", Location = new Point(330, 60), Size = new Size(110, 30), BackColor = Color.LightSkyBlue };
            btnModificar.Click += (s, e) => ModificarVehiculo();

            Button btnEliminar = new Button { Text = "Eliminar", Location = new Point(330, 98), Size = new Size(110, 30), BackColor = Color.LightCoral };
            btnEliminar.Click += (s, e) => EliminarVehiculo();

            Button btnLimpiar = new Button { Text = "Limpiar", Location = new Point(450, 22), Size = new Size(110, 30), BackColor = Color.LightGoldenrodYellow };
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            Controls.AddRange(new Control[] { btnAgregar, btnModificar, btnEliminar, btnLimpiar });

            dgvVehiculos = new DataGridView
            {
                Location = new Point(25, 200),
                Size = new Size(580, 270),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvVehiculos.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    txtIdVehiculo.Text = dgvVehiculos.Rows[e.RowIndex].Cells["id_vehiculo"].Value.ToString();
                    txtPlaca.Text = dgvVehiculos.Rows[e.RowIndex].Cells["placa"].Value.ToString();
                    txtMarca.Text = dgvVehiculos.Rows[e.RowIndex].Cells["marca"].Value.ToString();
                    txtModelo.Text = dgvVehiculos.Rows[e.RowIndex].Cells["modelo"].Value.ToString();
                    txtAnio.Text = dgvVehiculos.Rows[e.RowIndex].Cells["anio"]?.Value?.ToString() ?? "";
                    cboCliente.SelectedValue = dgvVehiculos.Rows[e.RowIndex].Cells["id_cliente"].Value;
                }
            };
            Controls.Add(dgvVehiculos);
        }

        private void CargarListaClientes()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT id_cliente, nombre FROM clientes", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboCliente.DataSource = dt;
                    cboCliente.DisplayMember = "nombre";
                    cboCliente.ValueMember = "id_cliente";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error clientes: " + ex.Message); }
        }

        private void CargarListaVehiculos()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
                {
                    conn.Open();
                    string sql = "SELECT v.id_vehiculo, v.placa, v.marca, v.modelo, v.anio, c.nombre AS cliente, v.id_cliente FROM vehiculos v JOIN clientes c ON v.id_cliente = c.id_cliente";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvVehiculos.DataSource = dt;
                    dgvVehiculos.Columns["id_cliente"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error vehículos: " + ex.Message); }
        }

        private void FormVehiculos_Load(object sender, EventArgs e)
        {

        }

        private void AgregarVehiculo()
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text) || string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Placa y marca son obligatorios");
                return;
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
                {
                    conn.Open();
                    string sql = "INSERT INTO vehiculos (placa, marca, modelo, anio, id_cliente) VALUES (@pl, @ma, @mo, @an, @cli)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@pl", txtPlaca.Text.Trim());
                    cmd.Parameters.AddWithValue("@ma", txtMarca.Text.Trim());
                    cmd.Parameters.AddWithValue("@mo", txtModelo.Text.Trim());

                    // ✅ Forma compatible con tu versión
                    if (string.IsNullOrWhiteSpace(txtAnio.Text))
                        cmd.Parameters.AddWithValue("@an", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@an", Convert.ToInt32(txtAnio.Text));

                    cmd.Parameters.AddWithValue("@cli", cboCliente.SelectedValue);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ Vehículo guardado");
                    CargarListaVehiculos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error agregar: " + ex.Message); }
        }

        private void ModificarVehiculo()
        {
            if (string.IsNullOrWhiteSpace(txtIdVehiculo.Text)) return;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
                {
                    conn.Open();
                    string sql = "UPDATE vehiculos SET placa=@pl, marca=@ma, modelo=@mo, anio=@an, id_cliente=@cli WHERE id_vehiculo=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@pl", txtPlaca.Text.Trim());
                    cmd.Parameters.AddWithValue("@ma", txtMarca.Text.Trim());
                    cmd.Parameters.AddWithValue("@mo", txtModelo.Text.Trim());

                    if (string.IsNullOrWhiteSpace(txtAnio.Text))
                        cmd.Parameters.AddWithValue("@an", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@an", Convert.ToInt32(txtAnio.Text));

                    cmd.Parameters.AddWithValue("@cli", cboCliente.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtIdVehiculo.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ Vehículo actualizado");
                    CargarListaVehiculos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error modificar: " + ex.Message); }
        }

        private void EliminarVehiculo()
        {
            if (string.IsNullOrWhiteSpace(txtIdVehiculo.Text)) return;
            if (MessageBox.Show("¿Eliminar?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM vehiculos WHERE id_vehiculo=@id", conn);
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtIdVehiculo.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ Vehículo eliminado");
                    CargarListaVehiculos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error eliminar: " + ex.Message); }
        }

        private void LimpiarCampos()
        {
            txtIdVehiculo.Clear();
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnio.Clear();
            dgvVehiculos.ClearSelection();
        }
    }
}