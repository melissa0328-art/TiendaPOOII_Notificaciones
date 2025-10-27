using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Acciones : IAcciones
    {
        private readonly List<ProductoElectronico> listaProductos = new List<ProductoElectronico>();

        public bool Agregar(ProductoElectronico producto)
        {
            if (producto == null) return false;
            listaProductos.Add(producto);
            return true;
        }

        List<Producto> IAcciones.Mostrar()
        {
            // Devuelve una copia de la lista como List<Producto>
            return new List<Producto>(listaProductos);
        }

        public List<ProductoElectronico> Mostrar()
        {
            return new List<ProductoElectronico>(listaProductos);
        }
    }
}
