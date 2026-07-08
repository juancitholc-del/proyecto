
using inventario;

public class InventarioTiendaVirtual
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

    public static List<Producto> productos = new List<Producto>();

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════╗");
            Console.WriteLine("║            SISTEMA DE INVENTARIO              ║");
            Console.WriteLine("║               TIENDA VIRTUAL                  ║");
            Console.WriteLine("╠═══════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Registrar Producto                        ║");
            Console.WriteLine("║  2. Listar Productos                          ║");
            Console.WriteLine("║  3. Actualizar Producto                       ║");
            Console.WriteLine("║  4. Eliminar Producto                         ║");
            Console.WriteLine("║  5. Buscar Producto                           ║");
            Console.WriteLine("║  6. Salir                                     ║");
            Console.WriteLine("╚═══════════════════════════════════════════════╝");   
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    registrarprod.RegistrarProducto();
                    break;
                case 2:
                    listarprod.ListarProductos();
                    break;
                case 3:
                    actualizarprod.ActualizarProducto();
                    break;
                case 4:
                    eliminarprod.EliminarProducto();
                    break;
                case 5:
                    buscarprod.BuscarProducto();
                    break;
                case 6:
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 6);
    }

    

    
   
    
}