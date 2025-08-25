namespace SistemaDePedidos
{
    public class Restaurante
    {
        public List<Platillo> Menu { get; private set; }
        public Queue<Pedido> PedidosEnEspera { get; private set; }
        public Stack<Pedido> HistorialPedidos { get; private set; }

        public Restaurante()
        {
            Menu = new List<Platillo>();
            PedidosEnEspera = new Queue<Pedido>();
            HistorialPedidos = new Stack<Pedido>();
        }

        // Métodos para Menú 
        public void AgregarPlatillo(Platillo p) => Menu.Add(p);

        public void EliminarPlatillo(string nombre)
        {
            var platillo = Menu.Find(x => x.Nombre.ToLower() == nombre.ToLower());
            if (platillo != null) Menu.Remove(platillo);
            else Console.WriteLine("Platillo no encontrado.");
        }

        public void MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ ---");
            if (Menu.Count == 0)
            {
                Console.WriteLine(" No hay platillos en el menú.");
            }
            else
            {
                foreach (var p in Menu)
                    Console.WriteLine(p);
            }
        }

        // Métodos para Pedidos 
        public void RegistrarPedido(Pedido pedido) => PedidosEnEspera.Enqueue(pedido);

        public Pedido VerProximoPedido() => PedidosEnEspera.Count > 0 ? PedidosEnEspera.Peek() : null;

        public Pedido AtenderPedido()
        {
            if (PedidosEnEspera.Count == 0) return null;
            var pedido = PedidosEnEspera.Dequeue();
            HistorialPedidos.Push(pedido);
            return pedido;
        }

        public Pedido UltimoPedidoEntregado() => HistorialPedidos.Count > 0 ? HistorialPedidos.Peek() : null;
    }
}

