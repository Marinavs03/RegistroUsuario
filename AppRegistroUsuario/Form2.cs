using MySql.Data.MySqlClient;
using AppRegistroUsuario.data;
using System;
using System.Text;
using System.Windows.Forms;

namespace AppRegistroUsuario
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Text = "Registro de Usuario";
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || 
                string.IsNullOrWhiteSpace(textBox2.Text) || 
                string.IsNullOrWhiteSpace(textBox3.Text) || 
                string.IsNullOrWhiteSpace(textBox4.Text) || 
                string.IsNullOrWhiteSpace(textBox8.Text))
            {
                MessageBox.Show("Por favor, rellena todos los campos obligatorios (Nombre, Apellidos, DNI y Email).", 
                    "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = textBox1.Text.Trim();
            string apellido1 = textBox2.Text.Trim();
            string apellido2 = textBox3.Text.Trim();
            string dni = textBox4.Text.Trim();
            string telefono = textBox5.Text.Trim();
            string direccion = textBox6.Text.Trim();
            string codigoPostal = textBox7.Text.Trim();
            string email = textBox8.Text.Trim();
            bool esAdmin = checkBox1.Checked;

            if (!email.Contains("@"))
            {
                MessageBox.Show("Por favor, introduce un email válido.", "Email inválido", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Connection.comOpen();

                string checkQuery = "SELECT COUNT(*) FROM usuario WHERE email = @email OR dni = @dni";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, Connection.comMaster);
                checkCmd.Parameters.AddWithValue("@email", email);
                checkCmd.Parameters.AddWithValue("@dni", dni);
                int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ya existe un usuario con ese email o DNI.", "Usuario duplicado", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string contraseñaTemporal = GenerateRandomPassword(10);
                string contraseñaHasheada = BCrypt.Net.BCrypt.HashPassword(contraseñaTemporal);

                string insertQuery = @"INSERT INTO usuario 
                    (nombre, apellido1, apellido2, dni, telefono, direccion, email, password, esAdmin) 
                    VALUES (@nombre, @apellido1, @apellido2, @dni, @telefono, @direccion, @email, @password, @esAdmin)";

                MySqlCommand insertCmd = new MySqlCommand(insertQuery, Connection.comMaster);
                insertCmd.Parameters.AddWithValue("@nombre", nombre);
                insertCmd.Parameters.AddWithValue("@apellido1", apellido1);
                insertCmd.Parameters.AddWithValue("@apellido2", apellido2);
                insertCmd.Parameters.AddWithValue("@dni", dni);
                insertCmd.Parameters.AddWithValue("@telefono", telefono);
                insertCmd.Parameters.AddWithValue("@direccion", direccion);
                insertCmd.Parameters.AddWithValue("@email", email);
                insertCmd.Parameters.AddWithValue("@password", contraseñaHasheada);
                insertCmd.Parameters.AddWithValue("@esAdmin", esAdmin ? 1 : 0);

                int rowsAffected = insertCmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Connection.comClose();

                    var correo = new Correo();
                    await correo.EnviarCorreoAsync(email, "Bienvenido - Tus credenciales de acceso", email, contraseñaTemporal);

                    MessageBox.Show($"Usuario registrado correctamente.\nSe ha enviado la contraseña al correo {email}.", 
                        "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarCampos();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el usuario.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el usuario:\n" + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.comClose();
            }
        }

        private string GenerateRandomPassword(int length = 10)
        {
            // Solo letras y números para evitar problemas con caracteres especiales
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var sb = new StringBuilder();
            var rnd = new Random();
            for (int i = 0; i < length; i++)
                sb.Append(caracteres[rnd.Next(caracteres.Length)]);
            return sb.ToString();
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            checkBox1.Checked = false;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            using (Form1 f1 = new Form1())
            {
                if (f1.ShowDialog() == DialogResult.OK)
                {
                    this.Close();
                }
                else
                {
                    this.Show();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Botón temporal para eliminar usuarios
            using (Form prompt = new Form())
            {
                prompt.Width = 400;
                prompt.Height = 180;
                prompt.Text = "Eliminar Usuario";
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.StartPosition = FormStartPosition.CenterParent;

                var lbl = new Label() { Left = 10, Top = 20, Text = "Email del usuario a eliminar:", Width = 200 };
                var txt = new TextBox() { Left = 10, Top = 50, Width = 360 };
                txt.Text = "mvarela@itpfp.com";
                var btnOk = new Button() { Text = "Eliminar", Left = 170, Width = 100, Top = 90, DialogResult = DialogResult.OK, BackColor = Color.IndianRed, ForeColor = Color.White };
                var btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 90, Top = 90, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txt);
                prompt.Controls.Add(btnOk);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    string emailToDelete = txt.Text.Trim();
                    if (string.IsNullOrEmpty(emailToDelete))
                    {
                        MessageBox.Show("Introduce un email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        Connection.comOpen();
                        string deleteQuery = "DELETE FROM usuario WHERE email = @email";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, Connection.comMaster);
                        deleteCmd.Parameters.AddWithValue("@email", emailToDelete);
                        int affected = deleteCmd.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            MessageBox.Show($"? Usuario '{emailToDelete}' eliminado correctamente.\n\nYa puedes registrarlo de nuevo.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"? No se encontró ningún usuario con el email '{emailToDelete}'.",
                                "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar usuario:\n" + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Connection.comClose();
                    }
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}

