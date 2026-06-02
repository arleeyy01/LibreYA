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
using System.Net;        // Necesario para el envío de correo
using System.Net.Mail;   // Necesario para el envío de correo

namespace LibreYA
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private int codigoGenerado;
        private string correoUsuario;

        // BOTÓN 1: ENVIAR CÓDIGO DE VERIFICACIÓN
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validar que la caja de texto no esté vacía
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Por favor, ingrese su usuario o correo electrónico.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            correoUsuario = textBox1.Text.Trim();

            // 2. Conexión a tu base de datos SistemaLibreYA
            string conexionString = "Data Source=LAPTOP-C1F9URQ1\\SQLEXPRESS;Initial Catalog=SistemaLibreYA;Integrated Security=True;";
            string query = "SELECT COUNT(1) FROM Usuarios WHERE Usuario = @dato OR Correo = @dato";

            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@dato", correoUsuario);

                    try
                    {
                        conexion.Open();
                        int existe = Convert.ToInt32(comando.ExecuteScalar());

                        // 3. Evaluar si el usuario existe
                        if (existe == 1)
                        {
                            // Generamos el PIN al azar de 6 dígitos y lo guardamos en tu variable global
                            Random rnd = new Random();
                            codigoGenerado = rnd.Next(100000, 1000000);

                            // Enviar el correo electrónico real
                            EnviarCorreoReal(correoUsuario, codigoGenerado);

                            MessageBox.Show("Se ha enviado un código de verificación a su correo registrado.", "Envío Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 4. PASO CLAVE: Abrimos el Form5 y le transferimos el código y el usuario
                            Form5 formCodigo = new Form5(codigoGenerado, correoUsuario);
                            formCodigo.Show();

                            this.Hide(); // Ocultamos el Form4
                        }
                        else
                        {
                            MessageBox.Show("El usuario o correo electrónico no está registrado.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error de base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // BOTÓN 2: REGRESAR AL LOGIN
        private void button2_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        // FUNCIÓN SMTP CONFIGURADA CON TU CORREO
        private void EnviarCorreoReal(string destinatario, int codigo)
        {
            try
            {
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress("joban.reyesunicervantes@gmail.com"); // Tu correo emisor
                correo.To.Add(destinatario); // Se envía al correo ingresado en el TextBox
                correo.Subject = "Código de Verificación - SistemaLibreYA";
                correo.Body = $"Hola,\n\nTu código de seguridad para restablecer la contraseña es: {codigo}\n\nTienes 30 segundos para ingresarlo.";
                correo.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                smtp.Port = 587;

                // AQUÍ USAS TU CORREO Y TU TOKEN GENERADO EN GOOGLE
                smtp.Credentials = new NetworkCredential("joban.reyesunicervantes@gmail.com", "elitooyrpisimsvw");
                smtp.EnableSsl = true;

                smtp.Send(correo);
            }
            catch (Exception ex)
            {
                // Respaldo en pantalla por si falla el token o no hay internet temporalmente
                MessageBox.Show($"[Modo Desarrollo] No se envió el correo real: {ex.Message}\n\n[CÓDIGO DE RESPALDO]: {codigo}", "Aviso");
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}