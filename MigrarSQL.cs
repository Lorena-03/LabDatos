using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;

namespace LabDatos
{
    public class MigrarSQL
    {
        private string connectionString;
        private string path;

        public MigrarSQL(string connectionString, string path)
        {
            this.connectionString = connectionString;
            this.path = path;
        }

        public void Migrar()
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            string query = @"
            IF NOT EXISTS (SELECT 1 FROM Ciudadanos WHERE Id = @Id)
            INSERT INTO Ciudadanos (Id, Nombre, Edad) 
            VALUES (@Id, @Nombre, @Edad)";

            using var cmd = new SqlCommand(query, conn);

            if (!File.Exists(path))
                throw new Exception("Archivo no encontrado");

            using var fs = new FileStream(path, FileMode.Open);
            using var reader = new BinaryReader(fs);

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
            }
        }
    }
}