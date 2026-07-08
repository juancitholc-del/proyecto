using System;
using System.Collections.Generic;
using System.Text;
using static InventarioTiendaVirtual;

namespace inventario
{
    public class registrarprod
    {
        public static void RegistrarProducto()
        {
            Producto nuevoProducto = new Producto();

            Console.Write("Ingrese el ID del producto: ");
            nuevoProducto.IdProducto = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el nombre del producto: ");
            nuevoProducto.Nombre = Console.ReadLine();

            Console.Write("Ingrese la categoría: ");
            nuevoProducto.Categoria = Console.ReadLine();

            Console.Write("Ingrese el precio: S/");
            nuevoProducto.Precio = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese el stock disponible: ");
            nuevoProducto.Stock = int.Parse(Console.ReadLine());

            productos.Add(nuevoProducto);

            Console.WriteLine("\nProducto registrado correctamente.");
        }
    }
}
