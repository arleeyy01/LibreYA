
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;        // Requerido para el reenvío de correos
using System.Net.Mail;   // Requerido para el reenvío de correos

namespace LibreYA
{
    public partial class Form5 : Form
    {
        // Variables globales para guardar lo que viene del Form4
        private int codigoCorrecto;
        private string correoDestinatario;
        private int tiempoRestante = 30;

        // Constructor modificado para recibir los datos del Form4
        public Form5(int codigo, string correo)
        {
            InitializeComponent();

            this.codigoCorrecto = codigo;
            this.correoDestinatario = correo;
        }

        // EVENTO LOAD: Se ejecuta automáticamente al abrir la ventana
        private void Form5_Load(object sender, EventArgs e)
        {
            // Coloca el correo dinámicamente en tu label explicativo
            lblCorreo.Text = $"Hemos enviado un código a: {correoDestinatario}";

            // Configurar e iniciar el cronómetro de 30 segundos
            tiempoRestante = 30;
            lblTiempo.Text = "Tiempo restante: 30s";
            button1.Enabled = false; // El button1 (Reenviar) empieza apagado por los 30s
            timer1.Start();          // Arranca el reloj
        }

        // EVENTO TICK DEL TIMER: Se ejecuta cada 1 segundo automáticamente
        private void timer1_Tick(object sender, EventArgs e)
        {
            tiempoRestante--;
            lblTiempo.Text = $"Tiempo restante: {tiempoRestante}s";

            if (tiempoRestante <= 0)
            {
                timer1.Stop(); // Detiene el contador
                lblTiempo.Text = "El código ha expirado.";
                button1.Enabled = true; // Se activa el button1 (Reenviar) tras vencer el tiempo
            }
        }

        // BUTTON 1: REENVIAR CÓDIGO
        private void button1_Click(object sender, EventArgs e)
        {
            // Generamos un nuevo PIN numérico
            Random rnd = new Random();
            codigoCorrecto = rnd.Next(100000, 1000000);

            // Enviamos el correo con tu cuenta institucional
            ReenviarCorreoReal(correoDestinatario, codigoCorrecto);
            MessageBox.Show("Se ha enviado un nuevo código de verificación.", "Código Reenviado");

            // Reiniciamos el segundero a 30s
            tiempoRestante = 30;
            lblTiempo.Text = "Tiempo restante: 30s";
            button1.Enabled = false; // Se vuelve a apagar el botón de reenvío hasta que pasen otros 30s
            textBox1.Clear();
            timer1.Start(); // Volvemos a encender el reloj
        }

        // BUTTON 2: VERIFICAR CÓDIGO (BOTÓN PRINCIPAL)
        private void button2_Click(object sender, EventArgs e)
        {
            // Validar si el tiempo ya llegó a 0
            if (tiempoRestante <= 0)
            {
                MessageBox.Show("El tiempo ha expirado. Por favor, solicita un nuevo código presionando Reenviar.", "Código Expirado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que no dejen la caja vacía
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Por favor, introduce el código de verificación de 6 dígitos.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Comparar lo ingresado con el código real
            if (textBox1.Text.Trim() == codigoCorrecto.ToString())
            {
                timer1.Stop(); // Detener el reloj
                MessageBox.Show("¡Código verificado con éxito!", "Validación Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                Form6 formFinal = new Form6(correoDestinatario);
                formFinal.Show();
                this.Hide();
            }
            else
            {
                // Si el código es incorrecto bota el error
                MessageBox.Show("El código ingresado es incorrecto. Verifícalo e intenta de nuevo.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
                textBox1.Focus();
            }
        }

        // FUNCIÓN AUXILIAR PARA EL REENVÍO SMTP (Ya con tu correo configurado)
        private void ReenviarCorreoReal(string destinatario, int codigo)
        {
            try
            {
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress("joban.reyesunicervantes@gmail.com"); // Tu correo emisor
                correo.To.Add(destinatario);
                correo.Subject = "Nuevo Código de Verificación - SistemaLibreYA";
                correo.Body = $"Tu nuevo código de seguridad de 6 dígitos es: {codigo}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                smtp.Port = 587;

                // RECUERDA: Cambia "TU_CONTRASEÑA_DE_16_LETRAS" por tu token real de Google
                smtp.Credentials = new NetworkCredential("joban.reyesunicervantes@gmail.com", "elitooyrpisimsvw");
                smtp.EnableSsl = true;
                smtp.Send(correo);
            }
            catch (Exception)
            {
                // Respaldo para ver el código en desarrollo si falla la conexión de correo o el token
                MessageBox.Show($"[Modo Desarrollo] CÓDIGO REENVIADO: {codigo}", "Aviso Reenvío");
            }
        }
    }
}