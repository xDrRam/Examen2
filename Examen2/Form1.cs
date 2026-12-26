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

                CargarLibrosDisponibles();
                ActualizarTablaLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión o carga: " + ex.Message);
            }
        }

        private void CargarLibrosDisponibles()
        {
            using (MySqlConnection conectar = new Conexion().GetConexion())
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
            if (dtpLimite.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha límite no puede ser antes de la fecha de inicio"); return;
            }

            try
            {
                using (MySqlConnection con = new Conexion().GetConexion())
                {
                    con.Open();
                    // Los dos cambios se guardan juntos. Si algo falla, no se guarda ninguno.
                    using MySqlTransaction transaccion = con.BeginTransaction();

                    // Solo aparta el libro si sigue disponible, por si otra persona lo prestó antes
                    MySqlCommand apartar = new MySqlCommand(
                        "UPDATE libro SET disponible = 0 WHERE id_libro = @l AND disponible = 1", con, transaccion);
                    apartar.Parameters.AddWithValue("@l", cboLibro.SelectedValue);
                    if (apartar.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Ese libro ya no está disponible");
                        return;
                    }

                    MySqlCommand prestar = new MySqlCommand(
                        "INSERT INTO prestamo_libro (id_socio, id_libro, fecha_inicio, fecha_limite) VALUES (@s, @l, @i, @lim)",
                        con, transaccion);
                    prestar.Parameters.AddWithValue("@s", cboSocio.SelectedValue);
                    prestar.Parameters.AddWithValue("@l", cboLibro.SelectedValue);
                    prestar.Parameters.AddWithValue("@i", dtpInicio.Value.Date);
                    prestar.Parameters.AddWithValue("@lim", dtpLimite.Value.Date);
                    prestar.ExecuteNonQuery();

                    transaccion.Commit();
                }
                MessageBox.Show("¡Préstamo Registrado!");
                CargarLibrosDisponibles();
                ActualizarTablaLibros(); // pra que salga 'No disponible'
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el préstamo: " + ex.Message);
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            string sql = "SELECT p.id_libro, s.nombre, l.titulo, p.fecha_limite, DATEDIFF(p.fecha_limite, CURDATE()) AS dias_restantes " +
                 "FROM prestamo_libro p JOIN socio s ON p.id_socio = s.id_socio " +
                 "JOIN libro l ON p.id_libro = l.id_libro WHERE p.devuelto = 0";
            using (MySqlConnection con = new Conexion().GetConexion())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReporte.DataSource = dt;
                dgvReporte.Columns["id_libro"].Visible = false;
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
            object idLibro = dgvReporte.CurrentRow.Cells["id_libro"].Value;
            string libroTitulo = dgvReporte.CurrentRow.Cells["titulo"].Value.ToString();

            try
            {
                using (MySqlConnection con = new Conexion().GetConexion())
                {
                    con.Open();
                    using MySqlTransaction transaccion = con.BeginTransaction();

                    // marcamos el préstamo como devuelto
                    string sqlUpdatePrestamo = "UPDATE prestamo_libro SET devuelto = 1 WHERE id_libro = @libro AND devuelto = 0";

                    // ponemos el libro disponible de nuevo
                    string sqlUpdateLibro = "UPDATE libro SET disponible = 1 WHERE id_libro = @libro";

                    MySqlCommand cmd1 = new MySqlCommand(sqlUpdatePrestamo, con, transaccion);
                    cmd1.Parameters.AddWithValue("@libro", idLibro);
                    cmd1.ExecuteNonQuery();

                    MySqlCommand cmd2 = new MySqlCommand(sqlUpdateLibro, con, transaccion);
                    cmd2.Parameters.AddWithValue("@libro", idLibro);
                    cmd2.ExecuteNonQuery();
                    transaccion.Commit();

                    MessageBox.Show("Libro '" + libroTitulo + "' devuelto con éxito.");

                    // actualizamos ambas tablas para ver los cambios
                    btnReporte_Click(null, null);
                    CargarLibrosDisponibles();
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

