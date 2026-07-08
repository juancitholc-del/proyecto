using System;
using System.Collections.Generic;
using System.Text;
using static InventarioTiendaVirtual;

namespace inventario
{
    public class eliminarprod
    {
        public static void EliminarProducto()
        {
            Console.Write("Ingrese el ID del producto a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            Producto producto = productos.Find(p => p.IdProducto == id);

            if (producto != null)
            {
                productos.Remove(producto);
                Console.WriteLine("Producto eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }
}
