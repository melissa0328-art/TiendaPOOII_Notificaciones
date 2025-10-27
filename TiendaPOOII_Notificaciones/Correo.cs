using System;
using System.Net;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace TiendaPOOII_Notificaciones
{
    internal class Correo : Notificaciones
    {
        private string correoEmisor = "2240160@gmail.com";
        private string contraseñaEmisor = "bsge yrfz kpze cjjc"; // Use app password or secure method
        private string smtpServidor = "smtp.gmail.com";
        private int smtpPuerto = 587;
        private bool usarSSL = true;
        private string correoReceptor = "2240160@gmail.com";
        public override void Enviar(string mensaje)
        {
            try
            {
                using (var clienteSmtp = new SmtpClient(smtpServidor, smtpPuerto))
                {
                    clienteSmtp.Credentials = new NetworkCredential(correoEmisor, contraseñaEmisor);
                    clienteSmtp.EnableSsl = usarSSL;
                    var correo = new MailMessage(correoEmisor, correoReceptor)
                    {
                        Subject = "Notificación de Tienda POO II",
                        Body = mensaje
                    };
                    clienteSmtp.Send(correo);
                    Console.WriteLine("Correo enviado exitosamente a " + correoReceptor);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al enviar correo: " + ex.Message);
            }
        }
    }
}

