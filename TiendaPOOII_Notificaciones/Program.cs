using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var acciones = new Acciones();
            bool salir = false;

            while (!salir)
            {
                MostrarMenu();
                Console.Write("Selecciona una opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarProducto(acciones);
                        break;
                    case "2":
                        MostrarProductos(acciones);
                        break;
                    case "3":
                        Console.WriteLine("===Sistema de Notificaciones Tienda POOII===");
                        Console.WriteLine("Enviando notificacion por correo...");
                        Notificaciones notificaciones = new Notificaciones();
                        string mensaje = "Se ha agregado un nuevo producto a la tienda.";
                        notificaciones.Enviar(mensaje);
                        break;
                    case "4":
                        Console.WriteLine("Notificacion por consola excitosa");
                        break;
                    case "5":
                        Log log = new Log();
                        log.Enviar("tu producto fue agregado correctamente");
                        
                        break;
                    case "6":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("===== TIENDA - MENÚ PRINCIPAL =====");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Notificar por correo");
            Console.WriteLine("4. Notificar por consola");
            Console.WriteLine("5. Notificar en log");
            Console.WriteLine("6. Salir");
            Console.WriteLine("===================================");
        }

        private static void AgregarProducto(Acciones acciones)
        {
            Console.WriteLine("--- Agregar Producto Electrónico ---");
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? string.Empty;

            decimal precio;
            while (true)
            {
                Console.Write("Precio: ");
                var inputPrecio = Console.ReadLine();
                if (decimal.TryParse(inputPrecio, NumberStyles.Number, CultureInfo.CurrentCulture, out precio))
                    break;
                Console.WriteLine("Precio inválido. Use formato numérico (por ejemplo 1234.56).");
            }

            int stock;
            while (true)
            {
                Console.Write("Stock: ");
                var inputStock = Console.ReadLine();
                if (int.TryParse(inputStock, out stock))
                    break;
                Console.WriteLine("Stock inválido. Introduzca un número entero.");
            }

            Console.Write("Categoría: ");
            var categoria = Console.ReadLine() ?? string.Empty;

            int garantia;
            while (true)
            {
                Console.Write("Garantía (meses): ");
                var inputGarantia = Console.ReadLine();
                if (int.TryParse(inputGarantia, out garantia))
                    break;
                Console.WriteLine("Garantía inválida. Introduzca un número entero de meses.");
            }

            var producto = new ProductoElectronico(nombre, precio, stock, categoria, garantia);
            var ok = acciones.Agregar(producto);
            Console.WriteLine(ok ? "Producto agregado correctamente." : "No se pudo agregar el producto.");
        }

        private static void MostrarProductos(Acciones acciones)
        {
            Console.WriteLine("--- Lista de Productos ---");
            var lista = acciones.Mostrar(); // Devuelve List<ProductoElectronico>

            if (lista == null || lista.Count == 0)
            {
                Console.WriteLine("No hay productos para mostrar.");
                return;
            }

            for (int i = 0; i < lista.Count; i++)
            {
                ProductoElectronico p = lista[i];
                Console.WriteLine($"Nombre: {p.Nombre} | Precio: {p.Precio:C} | Stock: {p.Stock} | Categoría: {p.Categoria} | Garantía: {p.Garantia} meses");
            }
        }
        
    }
}
