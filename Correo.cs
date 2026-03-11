using System;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;

namespace AppRegistroUsuario
{
    class Correo
    {
        public void enviarCorreo(string _to, string _subject, string _nombre, string _contraseña)
        {
            string from = "mvarela@itpfp.com";
            string password = "uyak tjjt wkxi ugnm";
            string alias = "ITP";

            //Leer el archivo HTML
            string body;
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Data\email.html");

            using (StreamReader reader = new StreamReader(filePath))
            {
                body = reader.ReadToEnd();
            }

            //Reemplaza los **
            body = body.Replace("nn", _nombre).Replace("**", _contraseña);

            //Configurar el correo
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(from, alias);
            mail.To.Add(_to);
            mail.Subject = _subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.Credentials = new System.Net.NetworkCredential(from, password);
            smtpClient.EnableSsl = true;

            try
            {
                smtpClient.Send(mail);
                MessageBox.Show("Correo enviado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar el correo electrónico: " + ex.Message);
            }
        }
    }
}