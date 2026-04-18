using MySql.Data.MySqlClient;
using System.Data;

namespace Examen2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarTablaLibros();
        }

        private void cboSocio_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                dtpInicio.Value = DateTime.Today;
                dtpLimite.Value = DateTime.Today.AddDays(14);

                Conexion con = new Conexion();

                // Cargar Socios
                using (MySqlConnection conectar = con.GetConexion())
                {
                    string sqlSocio = "SELECT id_socio, nombre FROM socio WHERE activo = 1";
                    MySqlDataAdapter daSocio = new MySqlDataAdapter(sqlSocio, conectar);
                    DataTable dtSocio = new DataTable();
                    daSocio.Fill(dtSocio);

                    cboSocio.DataSource = dtSocio;
                    cboSocio.DisplayMember = "nombre";
                    cboSocio.ValueMember = "id_socio";
                    cboSocio.SelectedIndex = -1;
                }

                // Cargar Libros
                using (MySqlConnection conectar = con.GetConexion())
                {
                    string sqlLibro = "SELECT id_libro, CONCAT(titulo, ' - ', autor) AS titulo_autor FROM libro WHERE disponible = 1";
                    MySqlDataAdapter daLibro = new MySqlDataAdapter(sqlLibro, conectar);
                    DataTable dtLibro = new DataTable();
                    daLibro.Fill(dtLibro);

                    cboLibro.DataSource = dtLibro;
                    cboLibro.DisplayMember = "titulo_autor";
                    cboLibro.ValueMember = "id_libro";
                    cboLibro.SelectedIndex = -1;
                }

                ActualizarTablaLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión o carga: " + ex.Message);
            }
        }
        public void ActualizarTablaLibros()
        {
            try
            {
                string sql = "SELECT id_libro, titulo, autor, genero, IF(disponible = 1, 'Sí', 'No') AS disponible FROM libro ORDER BY titulo ASC";
                Conexion con = new Conexion();
                using (MySqlConnection conectar = con.GetConexion())
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conectar);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar tabla: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboSocio.SelectedIndex == -1 || cboLibro.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona socio y libro"); return;
            }
            string sql = "INSERT INTO prestamo_libro (id_socio, id_libro, fecha_inicio, fecha_limite) VALUES (@s, @l, @i, @lim)";
            using (MySqlConnection con = new Conexion().GetConexion())
            {
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@s", cboSocio.SelectedValue);
                cmd.Parameters.AddWithValue("@l", cboLibro.SelectedValue);
                cmd.Parameters.AddWithValue("@i", dtpInicio.Value);
                cmd.Parameters.AddWithValue("@lim", dtpLimite.Value);
                con.Open(); cmd.ExecuteNonQuery();
                MessageBox.Show("¡Préstamo Registrado!");
                ActualizarTablaLibros(); // pra que salga 'No disponible'
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            string sql = "SELECT s.nombre, l.titulo, p.fecha_limite, DATEDIFF(p.fecha_limite, CURDATE()) AS dias_restantes " +
                 "FROM prestamo_libro p JOIN socio s ON p.id_socio = s.id_socio " +
                 "JOIN libro l ON p.id_libro = l.id_libro WHERE p.devuelto = 0";
            using (MySqlConnection con = new Conexion().GetConexion())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReporte.DataSource = dt;
            }
        }

        private void dgvReporte_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //si la columna es la de días restantes y el valor es menor a 0
            if (dgvReporte.Columns[e.ColumnIndex].Name == "dias_restantes")
            {
                if (e.Value != null && Convert.ToInt32(e.Value) < 0)
                {
                    e.CellStyle.BackColor = Color.Red;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (dgvReporte.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un préstamo del reporte para devolver.");
                return;
            }

            // obtenemos el ID del libro de la fila seleccionada
            string libroTitulo = dgvReporte.CurrentRow.Cells["titulo"].Value.ToString();

            try
            {
                using (MySqlConnection con = new Conexion().GetConexion())
                {
                    con.Open();
                    // marcamos el préstamo como devuelto (asumiendo que buscan por el título)
                    string sqlUpdatePrestamo = "UPDATE prestamo_libro p JOIN libro l ON p.id_libro = l.id_libro " +
                                               "SET p.devuelto = 1 WHERE l.titulo = @titulo AND p.devuelto = 0";

                    // ponemos el libro disponible de nuevo
                    string sqlUpdateLibro = "UPDATE libro SET disponible = 1 WHERE titulo = @titulo";

                    MySqlCommand cmd1 = new MySqlCommand(sqlUpdatePrestamo, con);
                    cmd1.Parameters.AddWithValue("@titulo", libroTitulo);
                    cmd1.ExecuteNonQuery();

                    MySqlCommand cmd2 = new MySqlCommand(sqlUpdateLibro, con);
                    cmd2.Parameters.AddWithValue("@titulo", libroTitulo);
                    cmd2.ExecuteNonQuery();

                    MessageBox.Show("Libro '" + libroTitulo + "' devuelto con éxito.");

                    // actualizamos ambas tablas para ver los cambios
                    btnReporte_Click(null, null);
                    ActualizarTablaLibros();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al devolver: " + ex.Message);
            }
        }
    }
}

