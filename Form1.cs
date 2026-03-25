using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LabDatos
{
    public partial class Form1 : Form
    {
        string path = "datos.dat";
        string connectionString = "Server=10.12.13.197;Database=LabDatos;User Id=sa;Password=1234;TrustServerCertificate=True;";
        const int TAM = 60;

        public Form1()
        {
            InitializeComponent();
            ConfigurarGrids();

        }
        void ConfigurarGrids()
        {
            dgvDatos.Columns.Clear();
            dgvIndexado.Columns.Clear();

            dgvCiudadanos.Columns.Clear();

            dgvCiudadanos.Columns.Add("Indice", "#");
            dgvCiudadanos.Columns.Add("Id", "ID");
            dgvCiudadanos.Columns.Add("Nombre", "Nombre");
            dgvCiudadanos.Columns.Add("Edad", "Edad");
            dgvCiudadanos.AllowUserToAddRows = false;

            dgvDatos.Columns.Add("Indice", "#");
            dgvDatos.Columns.Add("Id", "ID");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Edad", "Edad");

            dgvIndexado.Columns.Add("Indice", "#");
            dgvIndexado.Columns.Add("Id", "ID");
            dgvIndexado.Columns.Add("Nombre", "Nombre");
            dgvIndexado.Columns.Add("Edad", "Edad");

            dgvIndexado.ReadOnly = true;
            dgvIndexado.AllowUserToAddRows = false;
        }

        // AGREGAR
        private void btnAgregar_Click(object sender, System.EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id))
                {
                    MessageBox.Show("El ID debe ser numérico");
                    return;
                }

                if (!int.TryParse(txtEdad.Text, out int edad))
                {
                    MessageBox.Show("Edad inválida");
                    return;
                }

                int indice = dgvDatos.Rows.Count;
                if (dgvDatos.AllowUserToAddRows)
                    indice--;

                using var fs = new FileStream(path, FileMode.Append);
                using var w = new BinaryWriter(fs);

                // ESCRITURA CORRECTA
                w.Write(id);     // 4 bytes
                w.Write(edad);   // 4 bytes

                byte[] nombreBytes = Encoding.Unicode.GetBytes(txtNombre.Text.PadRight(26));
                w.Write(nombreBytes); // 52 bytes

                dgvDatos.Rows.Add(indice, id, txtNombre.Text, edad);

                txtId.Clear();
                txtNombre.Clear();
                txtEdad.Clear();
                txtId.Focus();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // BUSCAR NIVEL 1
        private void btnBuscar_Click(object sender, System.EventArgs e)
        {
            foreach (DataGridViewRow row in dgvDatos.Rows)
                row.DefaultCellStyle.BackColor = Color.White;

            if (int.TryParse(txtBuscar.Text, out int indice))
            {
                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (row.Cells[0].Value != null &&
                        int.Parse(row.Cells[0].Value.ToString()) == indice)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                        dgvDatos.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }
        //  BÚSQUEDA DIRECTA
      
        private void btnDirecta_Click(object sender, System.EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtBuscar2.Text, out int posicion))
                {
                    MessageBox.Show("Ingrese posición válida");
                    return;
                }

                if (!File.Exists(path))
                {
                    MessageBox.Show("No hay archivo");
                    return;
                }

                long tamaño = new FileInfo(path).Length;

                if (posicion < 0 || posicion * TAM >= tamaño)
                {
                    MessageBox.Show("Posición fuera de rango");
                    return;
                }

                Stopwatch sw = new Stopwatch();
                sw.Start();

                using var fs = new FileStream(path, FileMode.Open);
                using var reader = new BinaryReader(fs);

                fs.Seek(posicion * TAM, SeekOrigin.Begin);

                int id = reader.ReadInt32();
                int edad = reader.ReadInt32();

                byte[] bytesNombre = reader.ReadBytes(52);
                string nombre = Encoding.Unicode.GetString(bytesNombre).TrimEnd('\0', ' ');

                sw.Stop();

                dgvIndexado.Rows.Clear();
                dgvIndexado.Rows.Add(posicion, id, nombre, edad);

                lblDirecto.Text = "Tiempo Directo: " + sw.Elapsed.TotalMilliseconds.ToString("F4") + " ms";
                lblBytes.Text = "Bytes: 60";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //  BÚSQUEDA INDEXADA
        private void btnIndexada_Click(object sender, System.EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtBuscar2.Text, out int idBuscado))
                {
                    MessageBox.Show("Ingrese un ID numérico");
                    return;
                }

                if (!File.Exists(path))
                {
                    MessageBox.Show("No hay archivo");
                    return;
                }

                Stopwatch sw = new Stopwatch();
                sw.Start();

                using var fs = new FileStream(path, FileMode.Open);
                using var reader = new BinaryReader(fs);

                int indice = 0;
                bool encontrado = false;

                while (fs.Position < fs.Length)
                {
                    int id = reader.ReadInt32();
                    int edad = reader.ReadInt32();

                    byte[] bytesNombre = reader.ReadBytes(52);
                    string nombre = Encoding.Unicode.GetString(bytesNombre).TrimEnd('\0', ' ');

                    if (id == idBuscado)
                    {
                        dgvIndexado.Rows.Clear();
                        dgvIndexado.Rows.Add(indice, id, nombre, edad);
                        encontrado = true;
                        break;
                    }

                    indice++;
                }

                sw.Stop();

                if (!encontrado)
                {
                    MessageBox.Show("ID no encontrado");
                    return;
                }

                lblIndexado.Text = "Tiempo Indexado: " + sw.Elapsed.TotalMilliseconds.ToString("F4") + " ms";
                lblBytes.Text = "Bytes: 60";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // CARGAR DATOS
        private void btnCargarDatos_Click(object sender, System.EventArgs e)
        {
            dgvDatos.Rows.Clear();

            //CREAR COLUMNAS SI NO EXISTEN
            if (dgvDatos.Columns.Count == 0)
            {
                dgvDatos.Columns.Add("Indice", "#");
                dgvDatos.Columns.Add("Id", "ID");
                dgvDatos.Columns.Add("Nombre", "Nombre");
                dgvDatos.Columns.Add("Edad", "Edad");

                dgvDatos.AllowUserToAddRows = false;
            }

            if (!File.Exists(path))
            {
                MessageBox.Show("No hay archivo");
                return;
            }

            using var fs = new FileStream(path, FileMode.Open);
            using var reader = new BinaryReader(fs);

            int i = 0;

            while (fs.Position < fs.Length)
            {
                int id = reader.ReadInt32();
                int edad = reader.ReadInt32();

                byte[] bytesNombre = reader.ReadBytes(52);
                string nombre = System.Text.Encoding.Unicode.GetString(bytesNombre).Trim();

                dgvDatos.Rows.Add(i++, id, nombre, edad);
            }
        }

        // LIMPIAR
     
        private void btnLimpiar_Click(object sender, System.EventArgs e)
        {
            dgvDatos.Rows.Clear();

            if (File.Exists(path))
                File.Delete(path);
        }
        //Boton cargar nivel 3

        private void btnCargar_Click(object sender, EventArgs e)
        {
            dgvCiudadanos.Rows.Clear();

            //VERIFICAR Y CREAR COLUMNAS
            if (dgvCiudadanos.Columns.Count == 0)
            {
                dgvCiudadanos.Columns.Add("Indice", "#");
                dgvCiudadanos.Columns.Add("Id", "ID");
                dgvCiudadanos.Columns.Add("Nombre", "Nombre");
                dgvCiudadanos.Columns.Add("Edad", "Edad");

                dgvCiudadanos.AllowUserToAddRows = false;
            }

            if (!File.Exists(path))
            {
                MessageBox.Show("No hay archivo");
                return;
            }

            using var fs = new FileStream(path, FileMode.Open);
            using var reader = new BinaryReader(fs);

            int i = 0;

            while (fs.Position < fs.Length)
            {
                int id = reader.ReadInt32();
                int edad = reader.ReadInt32();

                byte[] bytesNombre = reader.ReadBytes(52);
                string nombre = System.Text.Encoding.Unicode.GetString(bytesNombre).Trim();

                dgvCiudadanos.Rows.Add(i++, id, nombre, edad);
            }
        }

        private async Task btnVerSQL_ClickAsync(object sender, EventArgs e)
        {
            dgvCiudadanos.Rows.Clear();

            string connectionString = "Server=192.168.6.199;Database=TuBD;User Id=sa;Password=1234;TrustServerCertificate=True";

            using var conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            string query = "SELECT Id, Nombre, Edad FROM Ciudadanos";

            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            int i = 0;

            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string nombre = reader.GetString(1);
                int edad = reader.GetInt32(2);

                dgvCiudadanos.Rows.Add(i++, id, nombre, edad);
            }
        }

        private void btnVerSQL_Click(object sender, EventArgs e)
        {
            dgvCiudadanos.Rows.Clear();

            if (dgvCiudadanos.Columns.Count == 0)
            {
                dgvCiudadanos.Columns.Add("Indice", "#");
                dgvCiudadanos.Columns.Add("Id", "ID");
                dgvCiudadanos.Columns.Add("Nombre", "Nombre");
                dgvCiudadanos.Columns.Add("Edad", "Edad");

                dgvCiudadanos.AllowUserToAddRows = false;
            }

            string connectionString = "Server=10.12.13.197;Database=LabDatos;User Id=sa;Password=1234;TrustServerCertificate=True";

            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                string query = "SELECT Id, Nombre, Edad FROM Ciudadanos ORDER BY Id";

                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                int i = 0;

                while (reader.Read())
                {
                    // CAMBIO AQUÍ
                    string id = reader.GetString(0);
                    string nombre = reader.GetString(1);
                    int edad = reader.GetInt32(2);

                    dgvCiudadanos.Rows.Add(i++, id, nombre, edad);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnMigrar_Click(object sender, EventArgs e)
        {
            try
            {
                // string connectionString = "Server=192.168.1.34;Database=LabDatos;User Id=sa;Password=1234;TrustServerCertificate=True";

                using var conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                string query = @"
        IF NOT EXISTS (SELECT 1 FROM Ciudadanos WHERE Id = @Id)
        INSERT INTO Ciudadanos (Id, Nombre, Edad) 
        VALUES (@Id, @Nombre, @Edad)";

                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(query, conn);

                using var fs = new FileStream(path, FileMode.Open);
                using var reader = new BinaryReader(fs);

                int total = (int)(fs.Length / 60);
                int contador = 0;

                progressBar1.Minimum = 0;
                progressBar1.Maximum = 100;
                progressBar1.Value = 0;

                lblPorcentaje.Text = "0%";

                while (fs.Position < fs.Length)
                {
                    int id = reader.ReadInt32();
                    int edad = reader.ReadInt32();

                    byte[] bytesNombre = reader.ReadBytes(52);
                    string nombre = Encoding.Unicode.GetString(bytesNombre).Trim();

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Edad", edad);

                    cmd.ExecuteNonQuery();

                    // PROGRESO %
                    contador++;
                    int porcentaje = (contador * 100) / total;

                    progressBar1.Value = porcentaje;
                    lblPorcentaje.Text = porcentaje + "%";

                    Application.DoEvents();
                }

                lblPorcentaje.Text = "100%";
                MessageBox.Show("Migración completada");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSincronizar_Click(object sender, EventArgs e)
        {
            //string connectionString = "Server=192.168.1.34;Database=LabDatos;User Id=sa;Password=1234;TrustServerCertificate=True";

            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                string query = "SELECT Id, Nombre, Edad FROM Ciudadanos";

                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                // IMPORTANTE: sobreescribe el archivo
                using var fs = new FileStream(path, FileMode.Create);
                using var writer = new BinaryWriter(fs);

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string nombre = reader["Nombre"].ToString();
                    int edad = Convert.ToInt32(reader["Edad"]);

                    writer.Write(id);
                    writer.Write(edad);

                    byte[] nombreBytes = Encoding.Unicode.GetBytes(nombre.PadRight(26));
                    writer.Write(nombreBytes);
                }

                MessageBox.Show("Datos sincronizados con archivo correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSecuencial_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtBuscar2.Text, out int idBuscado))
                {
                    MessageBox.Show("Ingrese un ID válido");
                    return;
                }

                if (!File.Exists(path))
                {
                    MessageBox.Show("No hay archivo");
                    return;
                }

                Stopwatch sw = new Stopwatch();
                sw.Start();

                using var fs = new FileStream(path, FileMode.Open);
                using var reader = new BinaryReader(fs);

                int posicion = 0;
                bool encontrado = false;

                while (fs.Position < fs.Length)
                {
                    int id = reader.ReadInt32();
                    int edad = reader.ReadInt32();

                    byte[] bytesNombre = reader.ReadBytes(52);
                    string nombre = System.Text.Encoding.Unicode.GetString(bytesNombre).Trim();

                    if (id == idBuscado)
                    {
                        dgvIndexado.Rows.Clear();
                        dgvIndexado.Rows.Add(posicion, id, nombre, edad);

                        encontrado = true;
                        break;
                    }

                    posicion++;
                }

                sw.Stop();

                if (!encontrado)
                {
                    MessageBox.Show("Registro no encontrado");
                    lblSecuencial.Text = "Tiempo Secuencial: 0 ms";
                    return;
                }

                // AQUÍ MUESTRA EL TIEMPO
                lblSecuencial.Text = "Tiempo Secuencial: " + sw.Elapsed.TotalMilliseconds.ToString("F4") + " ms";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}