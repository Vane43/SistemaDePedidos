using SistemaDePedidos;

class Program
{
    static void Main()
    {
        Restaurante restaurante = new Restaurante();

        // Agregamos platillos iniciales al menú
        restaurante.AgregarPlatillo(new Platillo("Pizza", "Comida Rápida", 8.55m));
        restaurante.AgregarPlatillo(new Platillo("Hamburguesa", "Comida Rápida", 6m));
        restaurante.AgregarPlatillo(new Platillo("Ensalada César", "Ensalada", 5.25m));

        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n-----SISTEMA DE RESTAURANTE-----");
            Console.WriteLine("1. Ver Menú");
            Console.WriteLine("2. Agregar Platillo");
            Console.WriteLine("3. Eliminar Platillo");
            Console.WriteLine("4. Realizar Pedido");
            Console.WriteLine("5. Ver próximo Pedido en Espera");
            Console.WriteLine("6. Atender Pedido");
            Console.WriteLine("7. Ver último Pedido Entregado");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            
            if (opcion == "1")
            {
                restaurante.MostrarMenu();
            }
            else if (opcion == "2")
            {
                Console.Write("Nombre del platillo: ");
                string nombre = Console.ReadLine();
                Console.Write("Categoría: ");
                string categoria = Console.ReadLine();
                Console.Write("Precio: ");
                decimal precio = Convert.ToDecimal(Console.ReadLine());
                restaurante.AgregarPlatillo(new Platillo(nombre, categoria, precio));
                Console.WriteLine("Platillo agregado al menú.");
            }
            else if (opcion == "3")
            {
                Console.Write("Nombre del platillo a eliminar: ");
                restaurante.EliminarPlatillo(Console.ReadLine());
            }
            else if (opcion == "4")
            {
                Console.Write("Nombre del cliente: ");
                Pedido nuevoPedido = new Pedido(Console.ReadLine());

                bool agregarMas = true;
                while (agregarMas)
                {
                    Console.WriteLine("\nSeleccione un platillo del menú:");
                    for (int i = 0; i < restaurante.Menu.Count; i++)
                        Console.WriteLine($"{i + 1}. {restaurante.Menu[i]}");

                    Console.Write("Número del platillo: ");
                    int indice = Convert.ToInt32(Console.ReadLine()) - 1;

                    if (indice >= 0 && indice < restaurante.Menu.Count)
                    {
                        nuevoPedido.Platillos.Add(restaurante.Menu[indice]);
                        Console.WriteLine("Platillo agregado al pedido.");
                    }
                    else
                    {
                        Console.WriteLine("Opción inválida.");
                    }

                    Console.Write("¿Agregar otro platillo? (s/n): ");
                    agregarMas = Console.ReadLine().ToLower() == "s";
                }

                restaurante.RegistrarPedido(nuevoPedido);
                Console.WriteLine("Pedido registrado.");
            }
            else if (opcion == "5")
            {
                var proximo = restaurante.VerProximoPedido();
                if (proximo != null) Console.WriteLine("Próximo pedido: " + proximo);
                else Console.WriteLine("No hay pedidos en espera.");
            }
            else if (opcion == "6")
            {
                var atendido = restaurante.AtenderPedido();
                if (atendido != null) Console.WriteLine("Pedido atendido: " + atendido);
                else Console.WriteLine("No hay pedidos en espera.");
            }
            else if (opcion == "7")
            {
                var ultimo = restaurante.UltimoPedidoEntregado();
                if (ultimo != null) Console.WriteLine("Último pedido entregado: " + ultimo);
                else Console.WriteLine("No hay pedidos entregados aún.");
            }
            else if (opcion == "0")
            {
                salir = true;
            }
            else
            {
                Console.WriteLine("Opción inválida.");
            }
        }

        Console.WriteLine("¡Muchas gracias por usar el sistema del restaurante!");
    }
}