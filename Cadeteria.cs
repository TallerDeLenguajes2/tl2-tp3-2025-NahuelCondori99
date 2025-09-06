public class Cadeteria
{
    private string nombre;
    private string telefono;
    private List<Cadete> cadetes;
    private List<Pedido> pedidos;

    public string Nombre { get { return nombre; } }
    public string Telefono { get { return telefono; } }
    public List<Cadete> Cadetes { get { return cadetes; } }
    public List<Pedido> Pedidos { get { return pedidos; } }

    public Cadeteria(string nombre, string telefono)
    {
        this.nombre = nombre;
        this.telefono = telefono;
        this.cadetes = new List<Cadete>();
        this.pedidos = new List<Pedido>();
    }

    public void AgregarCadete(Cadete cadete)
    {
        cadetes.Add(cadete);
    }

    public void TomarPedidos(Pedido pedido)
    {
        pedidos.Add(pedido);
    }

    public void CancelarPedido(Pedido pedido)
    {
        pedidos.Remove(pedido);
    }

    public int PedidosEntregados()
    {
        //expresion lambda para contar pedidos que cumplen con condicion (p.Estado = true)
        //return pedidos.Count(p => p.Estado);

        int contador = 0;
        foreach (var p in pedidos)
        {
            if (p.Estado)
            {
                contador++;
            }
        }
        return contador;
    }

    public int JornalACobrar(int idCadete)
    {
        var pedidosCadete = pedidos.Where(p => p.Cadete != null && p.Cadete.Id == idCadete && p.Estado);
        int total = pedidosCadete.Count() * 500;

        return total;
    }

    public bool AsignarCadeteAPedido(int idCadete, int idPedido)
    {
        Cadete cadete = cadetes.FirstOrDefault(c => c.Id == idCadete);
        Pedido pedido = pedidos.FirstOrDefault(p => p.Numero == idPedido);

        if (cadete != null && pedido != null)
        {
            pedido.AsignarCadete(cadete);
            return true;
        }
        return false;
    }

    public List<string> CadetesDisponibles()
    {
        var lista = new List<string>();

        foreach (Cadete c in cadetes)
        {
            int pedidosAsignados = pedidos.Count(p => p.Cadete != null && p.Cadete.Id == c.Id);
            lista.Add($"ID: {c.Id} | Nombre: {c.Nombre} | Pedidos activos: {pedidosAsignados}");

        }
        return lista;
    }

    public List<string> MostrarJornales()
    {
        var lista = new List<string>();

        foreach (var cadete in cadetes)
        {
            int jornal = JornalACobrar(cadete.Id);
            lista.Add($"{cadete.Nombre} cobra: {jornal}");
        }
        return lista;
    }

}