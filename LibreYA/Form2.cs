using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibreYA
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Tu validación actual (revisar que no haya campos vacíos)
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Por favor complete todos los campos", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // 2. Si los campos están llenos, intentamos guardar en la base de datos
                string conexionString = "Data Source=LAPTOP-C1F9URQ1\\SQLEXPRESS;Initial Catalog=SistemaLibreYA;Integrated Security=True;";
                string query = "INSERT INTO Usuarios (Nombre, Apellido, Usuario, Telefono, Correo, Contrasena) " +
                               "VALUES (@nombre, @apellido, @usuario, @telefono, @correo, @contrasena)";

                using (SqlConnection conexion = new SqlConnection(conexionString))
                {
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        // NOTA: Asegúrate de mapear cada textBox con el dato correcto. 
                        // Aquí asumí un orden lógico, ajústalo si tus textBox están en otro orden en el diseño:
                        comando.Parameters.AddWithValue("@nombre", textBox1.Text.Trim());
                        comando.Parameters.AddWithValue("@apellido", textBox2.Text.Trim());
                        comando.Parameters.AddWithValue("@usuario", textBox3.Text.Trim());
                        comando.Parameters.AddWithValue("@telefono", textBox4.Text.Trim());
                        comando.Parameters.AddWithValue("@correo", textBox5.Text.Trim());
                        comando.Parameters.AddWithValue("@contrasena", textBox6.Text);

                        try
                        {
                            conexion.Open();
                            comando.ExecuteNonQuery(); // Ejecuta el insert en SQL Server

                            // Si llega aquí, todo salió bien en la base de datos
                            MessageBox.Show("¡Usuario registrado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 3. Tu lógica original para cambiar de pantalla (se ejecuta SOLO si el registro fue exitoso)
                            Form1 frm = new Form1();
                            frm.Show();
                            this.Hide();
                        }
                        catch (SqlException ex)
                        {
                            // Si el usuario o correo ya existen en la base de datos
                            if (ex.Number == 2627)
                            {
                                MessageBox.Show("El nombre de usuario o el correo ya están registrados.", "Error de Duplicidad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            textBox1.Focus();
        }
    }
}
