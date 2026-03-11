using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace AppRegistroUsuario.data
{
    public static class Connection
    {
        // Cadena de conexión - AJUSTA SEGÚN TU CONFIGURACIÓN
        // Usuario root y contraseña proporcionada por el usuario
        private static readonly string connectionString = "server=localhost;database=login;uid=root;pwd=@Marinavs2003;";

        public static MySqlConnection comMaster = new MySqlConnection(connectionString);

        public static void comOpen()
        {
            // Ensure connection object exists
            if (comMaster == null)
            {
                comMaster = new MySqlConnection(connectionString);
            }

            try
            {
                if (comMaster.State == System.Data.ConnectionState.Closed || comMaster.State == System.Data.ConnectionState.Broken)
                {
                    comMaster.Open();
                }
            }
            catch (Exception ex)
            {
                // Mostrar mensaje y propagar la excepción para que quien llama pueda reaccionar
                MessageBox.Show("Error al abrir la conexión: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // propagar para que el flujo de registro/uso no intente ejecutar comandos sobre una conexión cerrada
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