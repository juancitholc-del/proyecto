using System;
using System.Collections.Generic;
using System.Text;
using static InventarioTiendaVirtual;

namespace inventario
{
    public class listarprod
    {
        public static void ListarProductos()
        {
            Console.Clear();
            Console.WriteLine("\n============ LISTADO DE PRODUCTOS ============");

            if (productos.Count == 0)
            {
                Console.WriteLine("No existen productos registrados.");
            }
            else
            {
                foreach (Producto producto in productos)
                {
                    
                    Console.WriteLine("╔════════════════════════════════════════════╗");
                    Console.WriteLine($"║ ID         : {producto.IdProducto,-30}║");
                    Console.WriteLine($"║ Nombre     : {producto.Nombre,-30}║");
                    Console.WriteLine($"║ Categoría  : {producto.Categoria,-30}║");
                    Console.WriteLine($"║ Precio     : S/. {producto.Precio.ToString("0.00"),-26}║");
                    Console.WriteLine($"║ Stock      : {producto.Stock + " unidades",-30}║");
                    Console.WriteLine("╚════════════════════════════════════════════╝");
                }
            }
        }
    }
}
