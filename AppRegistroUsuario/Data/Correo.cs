using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace AppRegistroUsuario.data
{
    public class Correo
    {
        // Se recomienda obtener estos valores de variables de entorno o user-secrets
        // Usar siempre mvarela@itpfp.com como remitente según lo solicitado
        private readonly string smtpHost = Environment.GetEnvironmentVariable("SMTP_HOST") ?? "smtp.gmail.com";
        private readonly int smtpPort = int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var p) ? p : 587;
        private readonly string smtpUser = Environment.GetEnvironmentVariable("SMTP_USER") ?? "mvarela@itpfp.com";
        private readonly string smtpPass = (Environment.GetEnvironmentVariable("SMTP_PASS") ?? "dwrs qjdr latf ixmf").Replace(" ", "");

        public async Task EnviarCorreoAsync(string to, string subject, string nombre, string contraseña)
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Data\email.html");
                string body = "";

                if (File.Exists(filePath))
                {
                    body = await File.ReadAllTextAsync(filePath);
                    body = body.Replace("nn", nombre).Replace("**", contraseña);
                }
                else
                {
                    // Si no existe el HTML, crear un cuerpo simple
                    body = $@"
                        <html>
                        <body>
                            <p>Hola,</p>
                            <p>Te facilitamos tus datos de acceso:</p>
                            <p><strong>Usuario:</strong> {nombre}<br>
                            <strong>Contraseña:</strong> {contraseña}</p>
                            <p>Un saludo,<br>El equipo</p>
                        </body>
                        </html>";
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("ITP", smtpUser));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = body };
                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();

                // Conectar
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);

                // Autenticar
                await client.AuthenticateAsync(smtpUser, smtpPass);

                // Enviar
                await client.SendAsync(message);

                // Desconectar
                await client.DisconnectAsync(true);

                MessageBox.Show($"✅ Correo enviado correctamente a: {to}\n\n📧 Revisa tu bandeja de entrada y SPAM.", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Mostrar error detallado
                string errorMsg = $"❌ Error al enviar correo:\n\n";
                errorMsg += $"📧 Destinatario: {to}\n";
                errorMsg += $"🔑 Usuario SMTP: {smtpUser}\n";
                errorMsg += $"🌐 Servidor: {smtpHost}:{smtpPort}\n\n";
                errorMsg += $"💥 Error:\n{ex.Message}";

                MessageBox.Show(errorMsg, "Error SMTP", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Lanzar excepción para que el llamador sepa que falló
                throw;
            }
        }
    }
}
