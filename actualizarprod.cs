using System;
using System.Collections.Generic;
using System.Text;
using static InventarioTiendaVirtual;

namespace inventario
{
    public class actualizarprod
    {
       public static void ActualizarProducto()
        {
            Console.Write("Ingrese el ID del producto a actualizar: ");
            int id = int.Parse(Console.ReadLine());

            Producto producto = null;

            foreach (Producto p in productos)
            {
                if (p.IdProducto == id)
                {
                    producto = p;
                    break;
                }
            }

            if (producto != null)
            {
                Console.Write("Nuevo nombre: ");
                producto.Nombre = Console.ReadLine();

                Console.Write("Nueva categoría: ");
                producto.Categoria = Console.ReadLine();

                Console.Write("Nuevo precio: ");
                producto.Precio = decimal.Parse(Console.ReadLine());

                Console.Write("Nuevo stock: ");
                producto.Stock = int.Parse(Console.ReadLine());

                Console.WriteLine("\nProducto actualizado correctamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }
}
