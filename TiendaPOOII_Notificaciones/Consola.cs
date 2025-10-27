using System;

namespace TiendaPOOII_Notificaciones
{
    internal class Consola : Notificaciones
    {
        public override void Enviar(string mensaje)
        {
            Console.WriteLine($"🔔 Notificación en consola: {mensaje}");
        }
    }
}

