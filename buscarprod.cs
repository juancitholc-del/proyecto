using System;
using System.Collections.Generic;
using System.Text;
using static InventarioTiendaVirtual;

namespace inventario
{
    public class buscarprod
    {
        public static void BuscarProducto()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════╗");
            Console.WriteLine("║════════════    BUSCAR PRODUCTO   ═════════════║");
            Console.WriteLine("╠═══════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Buscar por ID                             ║");
            Console.WriteLine("║  2. Buscar por Nombre                         ║");
            Console.WriteLine("║  3. Buscar por Categoría                      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════╝");
            Console.Write("Seleccione una opción: ");

            int opcionBusqueda = int.Parse(Console.ReadLine());

            bool encontrado = false;

            switch (opcionBusqueda)
            {
                case 1:
                    Console.Write("Ingrese el ID del producto: ");
                    int id = int.Parse(Console.ReadLine());

                    foreach (Producto producto in productos)
                    {
                        if (producto.IdProducto == id)
                        {
                            Console.Clear();
                            Console.WriteLine("╔═════════════════════════════════════════════╗");
                            Console.WriteLine("║══════════   PRODUCTO ENCONTRADO   ══════════║");
                            Console.WriteLine("╚═════════════════════════════════════════════╝");
                            Console.WriteLine("╔═════════════════════════════════════════════╗");
                            Console.WriteLine($"║ ID          : {producto.IdProducto,-30}║");
                            Console.WriteLine($"║ Nombre      : {producto.Nombre,-30}║");
                            Console.WriteLine($"║ Categoría   : {producto.Categoria,-30}║");
                            Console.WriteLine($"║ Precio      : S/ {producto.Precio,-27:F2}║");
                            Console.WriteLine($"║ Cantidad    : {producto.Stock,-30}║");                           
                            Console.WriteLine("╚═════════════════════════════════════════════╝");

                            encontrado = true;
                            break;
                        }
                    }
                    break;

                case 2:
                    Console.Write("Ingrese el nombre del producto: ");
                    string nombre = Console.ReadLine().ToLower();

                    foreach (Producto producto in productos)
                    {
                        if (producto.Nombre.ToLower().Contains(nombre))
                        {
                            Console.Clear();
                            Console.WriteLine("╔═════════════════════════════════════════════╗");
                            Console.WriteLine("║══════════   PRODUCTO ENCONTRADO   ══════════║");
                            Console.WriteLine("╚═════════════════════════════════════════════╝");
                            Console.WriteLine("╔═════════════════════════════════════════════╗");
                            Console.WriteLine($"║ ID          : {producto.IdProducto,-30}║");
                            Console.WriteLine($"║ Nombre      : {producto.Nombre,-30}║");
                            Console.WriteLine($"║ Categoría   : {producto.Categoria,-30}║");
                            Console.WriteLine($"║ Precio      : S/ {producto.Precio,-27:F2}║");
                            Console.WriteLine($"║ Cantidad    : {producto.Stock,-30}║");
                            Console.WriteLine("╚═════════════════════════════════════════════╝");

                            encontrado = true;
                        }
                    }
                    break;

                case 3:
                    Console.Write("Ingrese la categoría: ");
                    string categoria = Console.ReadLine().ToLower();

                    foreach (Producto producto in productos)
                    {
                        if (producto.Categoria.ToLower().Contains(categoria))
                        {
                            Console.Clear();
                            Console.WriteLine("╔═════════════════════════════════════════════╗");
                            Console.WriteLine("║══════════   PRODUCTO ENCONTRADO   ══════════║");
                            Console.WriteLine("╚═════════════════════════════════════════════╝");
                            Console.WriteLine("╔═════════════════════════════════════════════╗");
                            Console.WriteLine($"║ ID          : {producto.IdProducto,-30}║");
                            Console.WriteLine($"║ Nombre      : {producto.Nombre,-30}║");
                            Console.WriteLine($"║ Categoría   : {producto.Categoria,-30}║");
                            Console.WriteLine($"║ Precio      : S/ {producto.Precio,-27:F2}║");
                            Console.WriteLine($"║ Cantidad    : {producto.Stock,-30}║");
                            Console.WriteLine("╚═════════════════════════════════════════════╝"); ;

                            encontrado = true;
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            if (!encontrado)
            {
                Console.Clear();
                Console.Beep();

                Console.WriteLine("╔═══════════════════════════════════════════════╗");               
                Console.WriteLine("║           Producto no encontrado.             ║");
                Console.WriteLine("╚═══════════════════════════════════════════════╝");
            }
        }
    }
}
