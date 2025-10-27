using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class ProductoElectronico : Producto
    {
        public ProductoElectronico(string nombre, decimal precio, int stock, string categoria, int garantiaMeses)
            : base(nombre, precio, stock, categoria)
        {
            Garantia = garantiaMeses;
        }

        public int Garantia { get; set; }
    }
}