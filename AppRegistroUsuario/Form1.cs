using MySql.Data.MySqlClient;
using AppRegistroUsuario.data;  
using System;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;
using System.Windows.Forms;

namespace AppRegistroUsuario
{
    public partial class Form1 : Form
    {
        private string emailUsuario;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Login";
            // Suscribir evento para recuperar contraseña
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Rellena todos los campos", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Connection.comOpen();

                string usuario = textBox1.Text.Trim();
                string contrasena = textBox2.Text.Trim();

                string query = "SELECT password, esAdmin FROM usuario WHERE email = @usuario;";
                MySqlCommand cmd = new MySqlCommand(query, Connection.comMaster);
                cmd.Parameters.AddWithValue("@usuario", usuario);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    reader.Close();
                    MessageBox.Show("Usuario no encontrado.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string hashGuardado = reader["password"].ToString();
                bool esAdmin = Convert.ToBoolean(reader["esAdmin"]);
                reader.Close();

                if (BCrypt.Net.BCrypt.Verify(contrasena, hashGuardado))
                {
                    emailUsuario = usuario;

                    MessageBox.Show("Login exitoso", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();

                    if (esAdmin)
                    {
                        // Si es admin, abrir Form4
                        using (Form4 f4 = new Form4(emailUsuario))
                        {
                            f4.ShowDialog();
                        }
                    }
                    else
                    {
                        // Si es usuario normal, abrir Form3
                        using (Form3 f3 = new Form3(emailUsuario))
                        {
                            f3.ShowDialog();
                        }
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar iniciar sesión: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.comClose();
            }
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private string GenerateRandomPassword(int length = 8)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var sb = new StringBuilder();
            var rnd = new Random();
            for (int i = 0; i < length; i++)
                sb.Append(caracteres[rnd.Next(caracteres.Length)]);
            return sb.ToString();
        }

        private async void linkLabel1_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            string email = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                // Pedir email si el campo está vacío
                using (Form prompt = new Form())
                {
                    prompt.Width = 420;
                    prompt.Height = 150;
                    prompt.Text = "Recuperar contraseña";
                    var lbl = new Label() { Left = 10, Top = 20, Text = "Introduce tu correo:", Width = 120 };
                    var txt = new TextBox() { Left = 140, Top = 20, Width = 240 };
                    var btnOk = new Button() { Text = "Aceptar", Left = 140, Width = 100, Top = 60, DialogResult = DialogResult.OK };
                    var btnCancel = new Button() { Text = "Cancelar", Left = 260, Width = 100, Top = 60, DialogResult = DialogResult.Cancel };
                    prompt.Controls.Add(lbl);
                    prompt.Controls.Add(txt);
                    prompt.Controls.Add(btnOk);
                    prompt.Controls.Add(btnCancel);
                    prompt.AcceptButton = btnOk;
                    prompt.CancelButton = btnCancel;
                    if (prompt.ShowDialog(this) == DialogResult.OK)
                        email = txt.Text.Trim();
                }
            }

            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                MessageBox.Show("Introduce un correo válido para recuperar la contraseña.", "Email inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Connection.comOpen();
                if (Connection.comMaster == null || Connection.comMaster.State != System.Data.ConnectionState.Open)
                {
                    MessageBox.Show("No se pudo conectar a la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Comprobar que el email existe
                string checkQuery = "SELECT COUNT(*) FROM usuario WHERE email = @email";
                var checkCmd = new MySqlCommand(checkQuery, Connection.comMaster);
                checkCmd.Parameters.AddWithValue("@email", email);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (exists == 0)
                {
                    MessageBox.Show("El usuario no está registrado.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Generar contraseña temporal
                string tempPass = GenerateRandomPassword(10);
                string hashed = BCrypt.Net.BCrypt.HashPassword(tempPass);

                // Actualizar BBDD con la contraseña hasheada
                string updateQuery = "UPDATE usuario SET password = @password WHERE email = @email";
                var updCmd = new MySqlCommand(updateQuery, Connection.comMaster);
                updCmd.Parameters.AddWithValue("@password", hashed);
                updCmd.Parameters.AddWithValue("@email", email);
                int affected = updCmd.ExecuteNonQuery();
                if (affected <= 0)
                {
                    MessageBox.Show("No se pudo actualizar la contraseña en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Enviar correo con la contraseña temporal
                var correo = new AppRegistroUsuario.data.Correo();
                await correo.EnviarCorreoAsync(email, "Recuperación de contraseña", email, tempPass);

                MessageBox.Show("Se ha enviado una contraseña temporal al correo indicado. Cámbiala al iniciar sesión.", "Correo enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Mostrar formulario de login
                this.Hide();
                using (var f1 = new Form1())
                {
                    f1.ShowDialog();
                }
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al recuperar la contraseña:\n" + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.comClose();
            }
        }

        private bool PromptChangePassword(string email)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 380;
                prompt.Height = 220;
                prompt.Text = "Cambiar contraseña";
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.StartPosition = FormStartPosition.CenterParent;

                var lbl1 = new Label() { Left = 10, Top = 20, Text = "Nueva contraseña:", Width = 120 };
                var txt1 = new TextBox() { Left = 140, Top = 20, Width = 200, UseSystemPasswordChar = true };
                var lbl2 = new Label() { Left = 10, Top = 60, Text = "Confirmar:", Width = 120 };
                var txt2 = new TextBox() { Left = 140, Top = 60, Width = 200, UseSystemPasswordChar = true };
                var btnOk = new Button() { Text = "Cambiar", Left = 140, Width = 100, Top = 100, DialogResult = DialogResult.OK };
                var btnCancel = new Button() { Text = "Cancelar", Left = 250, Width = 90, Top = 100, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(lbl1);
                prompt.Controls.Add(txt1);
                prompt.Controls.Add(lbl2);
                prompt.Controls.Add(txt2);
                prompt.Controls.Add(btnOk);
                prompt.Controls.Add(btnCancel);

                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    string newPass = txt1.Text.Trim();
                    string confirm = txt2.Text.Trim();
                    if (string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirm))
                    {
                        MessageBox.Show("Rellena ambos campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (newPass != confirm)
                    {
                        MessageBox.Show("Las contraseñas no coinciden", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    if (newPass.Length < 8)
                    {
                        MessageBox.Show("La contraseña debe tener al menos 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    try
                    {
                        string hashed = BCrypt.Net.BCrypt.HashPassword(newPass);
                        string query = "UPDATE usuario SET password = @password WHERE email = @email";
                        MySqlCommand cmd = new MySqlCommand(query, Connection.comMaster);
                        cmd.Parameters.AddWithValue("@password", hashed);
                        cmd.Parameters.AddWithValue("@email", email);
                        int affected = cmd.ExecuteNonQuery();
                        return affected > 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al cambiar la contraseña: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                return false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}