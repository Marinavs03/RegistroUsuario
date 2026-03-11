using MySql.Data.MySqlClient;
using AppRegistroUsuario.data;  
using System;
using System.Data;
using System.Windows.Forms;

namespace AppRegistroUsuario
{
    public partial class Form4 : Form
    {
        private ToolStripMenuItem editarToolStripMenuItem;
        private ToolStripMenuItem eliminarToolStripMenuItem;
        private string emailUsuario;
        private DataTable dtUsuarios; // Para almacenar todos los datos

        public Form4()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        public Form4(string email) : this()
        {
            emailUsuario = email;
            this.Text = $"Panel de Administración - {email}";

            // PROTECCIÓN: Verificar que el usuario sea admin
            VerificarAccesoAdmin(email);
        }

        private void VerificarAccesoAdmin(string email)
        {
            try
            {
                Connection.comOpen();

                string query = "SELECT esAdmin FROM usuario WHERE email = @email";
                MySqlCommand cmd = new MySqlCommand(query, Connection.comMaster);
                cmd.Parameters.AddWithValue("@email", email);

                object result = cmd.ExecuteScalar();

                if (result == null || Convert.ToInt32(result) != 1)
                {
                    MessageBox.Show("Acceso denegado. No tienes permisos de administrador.", "Acceso Denegado",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar permisos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            finally
            {
                Connection.comClose();
            }
        }

        private void ConfigurarFormulario()
        {
            // Asignar el menú contextual al DataGridView
            dataGridView1.ContextMenuStrip = contextMenuStrip1;

            // Crear elementos del menú contextual
            editarToolStripMenuItem = new ToolStripMenuItem("Editar");
            eliminarToolStripMenuItem = new ToolStripMenuItem("Eliminar");

            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editarToolStripMenuItem, eliminarToolStripMenuItem });

            // Conectar los eventos del menú
            editarToolStripMenuItem.Click += editarToolStripMenuItem_Click;
            eliminarToolStripMenuItem.Click += eliminarToolStripMenuItem_Click;

            dataGridView1.AllowUserToAddRows = false;

            // Enlazar otros eventos
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            button1.Click += button1_Click;

            // NUEVO: Evento para filtrar en tiempo real
            textBox1.TextChanged += textBox1_TextChanged;

            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                Connection.comOpen();

                string queryDatosUsuario = "SELECT nombre, apellido1, apellido2, dni, email FROM usuario";

                MySqlCommand cmdDatosUsuario = new MySqlCommand(queryDatosUsuario, Connection.comMaster);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmdDatosUsuario);

                dtUsuarios = new DataTable();
                adapter.Fill(dtUsuarios);

                MostrarDatos(dtUsuarios);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos de usuarios: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.comClose();
            }
        }

        private void MostrarDatos(DataTable dt)
        {
            dataGridView1.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                dataGridView1.Rows.Add(
                    row["nombre"].ToString(),
                    row["apellido1"].ToString(),
                    row["apellido2"].ToString(),
                    row["dni"].ToString(),
                    row["email"].ToString()
                );
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (dtUsuarios == null) return;

            string filtro = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(filtro))
            {
                // Si no hay filtro, mostrar todos
                MostrarDatos(dtUsuarios);
            }
            else
            {
                // Filtrar por cualquier campo
                DataView dv = dtUsuarios.DefaultView;
                dv.RowFilter = string.Format(
                    "nombre LIKE '%{0}%' OR apellido1 LIKE '%{0}%' OR apellido2 LIKE '%{0}%' OR dni LIKE '%{0}%' OR email LIKE '%{0}%'",
                    filtro.Replace("'", "''") // Escapar comillas simples
                );

                MostrarDatos(dv.ToTable());
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        //Link azul para registrar usuarios
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (Form2 f2 = new Form2())
            {
                this.Hide();
                f2.ShowDialog();
                this.Show();
            }
        }

        //Tabla 
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }




        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                dataGridView1.BeginEdit(true);
            }
            else
            {
                MessageBox.Show("No hay ninguna fila seleccionada para editar.");
            }
        }


        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
                {
                    int rowIndex = dataGridView1.CurrentRow.Index;
                    string email = dataGridView1.Rows[rowIndex].Cells[4].Value?.ToString();

                    if (string.IsNullOrEmpty(email))
                    {
                        MessageBox.Show("No se pudo obtener el email del usuario", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Confirmar eliminación
                    DialogResult result = MessageBox.Show(
                        $"¿Estás seguro de eliminar al usuario:\n\n{email}?\n\nEsta acción no se puede deshacer.",
                        "Confirmar eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result == DialogResult.Yes)
                    {
                        Connection.comOpen();

                        string deleteQuery = "DELETE FROM usuario WHERE email = @email";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, Connection.comMaster);
                        deleteCmd.Parameters.AddWithValue("@email", email);

                        int affected = deleteCmd.ExecuteNonQuery();
                        Connection.comClose();

                        if (affected > 0)
                        {
                            MessageBox.Show("Usuario eliminado correctamente", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Recargar datos
                            CargarDatos();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el usuario", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un usuario para eliminar", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Connection.comMaster.State == System.Data.ConnectionState.Open)
                    Connection.comClose();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Refrescar datos desde la base de datos
            CargarDatos();
            textBox1.Clear();
            MessageBox.Show("Datos actualizados correctamente", "Actualización",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}