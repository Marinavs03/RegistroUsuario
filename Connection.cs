using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace AppRegistroUsuario.data
{
    public static class Connection
    {
        // Cadena de conexión - AJUSTA SEGÚN TU CONFIGURACIÓN
        private static readonly string connectionString = "server=localhost;database=login;uid=root;pwd=;";

        // Propiedad pública para acceder a la conexión
        public static MySqlConnection comMaster { get; private set; }

        // Constructor estático para inicializar la conexión
        static Connection()
        {
            comMaster = new MySqlConnection(connectionString);
        }

        public static void comOpen()
        {
            try
            {
                if (comMaster.State == System.Data.ConnectionState.Closed)
                {
                    comMaster.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la conexión: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void comClose()
        {
            try
            {
                if (comMaster.State == System.Data.ConnectionState.Open)
                {
                    comMaster.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar la conexión: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}