using MySql.Data.MySqlClient;
using AppRegistroUsuario.data;
using System;
using System.Windows.Forms;
using BCrypt.Net;

namespace AppRegistroUsuario
{
    public partial class Form3 : Form
    {
        private string emailUsuario;

        public Form3()
        {
            InitializeComponent();
        }

        public Form3(string email) : this()
        {
            emailUsuario = email;
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                Connection.comOpen();

                string query = @"SELECT nombre, apellido1, apellido2, dni, telefono, direccion, email 
                               FROM usuario WHERE email = @email";

                MySqlCommand cmd = new MySqlCommand(query, Connection.comMaster);
                cmd.Parameters.AddWithValue("@email", emailUsuario);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textBox1.Text = reader["nombre"].ToString();
                    textBox2.Text = reader["apellido1"].ToString();
                    textBox4.Text = reader["apellido2"].ToString();
                    textBox5.Text = reader["dni"].ToString();
                    textBox3.Text = reader["telefono"].ToString();
                    textBox6.Text = reader["direccion"].ToString();
                    textBox7.Text = reader["email"].ToString();
                    textBox7.Enabled = false; // No permitir cambiar el email
                    textBox8.UseSystemPasswordChar = true;
                    textBox8.Text = ""; // Campo vacío para cambiar contraseña
                }
                else
                {
                    MessageBox.Show("No se encontraron datos del usuario", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.comClose();
            }
        }

        private void button1_Click(object sender, EventArgs e) // Botón Editar
        {
            DialogResult resultado = MessageBox.Show("¿Seguro que quieres modificar tus datos?",
                "Modificar cuenta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Connection.comOpen();

                    // Validar campos vacíos
                    if (string.IsNullOrWhiteSpace(textBox1.Text) || 
                        string.IsNullOrWhiteSpace(textBox2.Text) ||
                        string.IsNullOrWhiteSpace(textBox5.Text) ||
                        string.IsNullOrWhiteSpace(textBox3.Text))
                    {
                        MessageBox.Show("Por favor, rellena todos los campos obligatorios", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Validar teléfono
                    if (!int.TryParse(textBox3.Text.Trim(), out int telefono))
                    {
                        MessageBox.Show("El teléfono debe ser un número válido", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Si se ingresó una nueva contraseña, actualizar también
                    string query;
                    MySqlCommand cmd;

                    if (!string.IsNullOrWhiteSpace(textBox8.Text))
                    {
                        // Actualizar con nueva contraseña
                        string nuevaPassword = textBox8.Text.Trim();

                        if (nuevaPassword.Length < 8)
                        {
                            MessageBox.Show("La contraseña debe tener al menos 8 caracteres", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(nuevaPassword);

                        query = @"UPDATE usuario SET 
                                   nombre = @nombre,
                                   apellido1 = @apellido1,
                                   apellido2 = @apellido2,
                                   dni = @dni,
                                   telefono = @telefono,
                                   direccion = @direccion,
                                   password = @password
                                   WHERE email = @email";

                        cmd = new MySqlCommand(query, Connection.comMaster);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                    }
                    else
                    {
                        // Actualizar sin cambiar contraseña
                        query = @"UPDATE usuario SET 
                                   nombre = @nombre,
                                   apellido1 = @apellido1,
                                   apellido2 = @apellido2,
                                   dni = @dni,
                                   telefono = @telefono,
                                   direccion = @direccion
                                   WHERE email = @email";

                        cmd = new MySqlCommand(query, Connection.comMaster);
                    }

                    cmd.Parameters.AddWithValue("@nombre", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@apellido1", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@apellido2", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@dni", textBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefono", telefono);
                    cmd.Parameters.AddWithValue("@direccion", textBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", emailUsuario);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Datos actualizados correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Limpiar campo de contraseña después de actualizar
                        textBox8.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Connection.comClose();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e) // Botón Dar de Baja
        {
            DialogResult resultado = MessageBox.Show(
                "¿Seguro que quieres darte de baja?\n\n⚠️ Esta acción ELIMINARÁ permanentemente tu cuenta y no se puede deshacer.",
                "Dar de baja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Connection.comOpen();

                    string query = "DELETE FROM usuario WHERE email = @email";
                    MySqlCommand cmd = new MySqlCommand(query, Connection.comMaster);
                    cmd.Parameters.AddWithValue("@email", emailUsuario);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Tu cuenta ha sido eliminada correctamente.\n\nSerás redirigido al inicio.", 
                            "Cuenta Eliminada",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cerrar Form3 y volver al registro/login
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la cuenta. Intenta de nuevo.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar la cuenta: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Connection.comClose();
                }
            }
        }
    }
}