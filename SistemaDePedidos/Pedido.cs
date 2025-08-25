namespace SistemaDePedidos
{
    public class Pedido
    {
        public string Cliente { get; set; }
        public List<Platillo> Platillos { get; set; }

        public Pedido(string cliente)
        {
            Cliente = cliente;
            Platillos = new List<Platillo>();
        }

        public override string ToString()
        {
            string lista = string.Join(", ", Platillos.ConvertAll(p => p.Nombre));
            return $"Cliente: {Cliente} | Platillos: {lista}";
        }

    }
}
