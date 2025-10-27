using System;
using System.IO;

namespace TiendaPOOII_Notificaciones
{
    internal class Log : Notificaciones
    {
        public override void Enviar(string mensaje)
        {
            string rutaEscritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string rutaArchivoLog = Path.Combine(rutaEscritorio, "log.txt");
    
            File.AppendAllText(rutaArchivoLog, $"{DateTime.Now}: {mensaje}{Environment.NewLine}");
            
            Console.WriteLine($"Notificación guardada en:{rutaArchivoLog}");
        }
    }
}

