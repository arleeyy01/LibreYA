using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LibreYA
{
    public partial class Form6 : Form
    {
        private string correoUsuario;

        public Form6(string correo)
        {
            InitializeComponent();
            this.correoUsuario = correo;
        }

        // CAMBIADO: Ahora se llama button1_Click para que encaje con tu diseñador
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validar que no estén vacíos usando tus cajas de texto reales (txtNuevaContra y textBox1)
            if (string.IsNullOrWhiteSpace(txtNuevaContra.Text) || string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Por favor, llene ambos campos de contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validar que las contraseñas sean idénticas
            if (txtNuevaContra.Text != textBox1.Text)
            {
                MessageBox.Show("Las contraseñas ingresadas no coinciden. Verifíquelas.", "Error de coincidencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear(); // Borra la segunda caja (textBox1) sin errores porque sí es un TextBox
                textBox1.Focus(); // Pone el cursor ahí
                return;
            }

            // 3. Modificación en la Base de Datos SQL Server
            string conexionString = "Data Source=LAPTOP-C1F9URQ1\\SQLEXPRESS;Initial Catalog=SistemaLibreYA;Integrated Security=True;";
            string query = "UPDATE Usuarios SET Contrasena = @nuevaClave WHERE Correo = @dato OR Usuario = @dato";

            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    // Usamos el texto de tu primera caja real
                    comando.Parameters.AddWithValue("@nuevaClave", txtNuevaContra.Text.Trim());
                    comando.Parameters.AddWithValue("@dato", correoUsuario);

                    try
                    {
                        conexion.Open();
                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("¡Su contraseña ha sido restablecida con éxito! Ya puede iniciar sesión.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Form1 login = new Form1();
                            login.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar la contraseña. El usuario no fue encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}