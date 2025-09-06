public class Cadete
{
    private int id;
    private string nombre;
    private string telefono;
   // private List<Pedido> pedidos;

    public int Id { get { return id; } }
    public string Nombre { get { return nombre; } }
    public string Telefono { get { return telefono; } }
    //public List<Pedido> Pedidos { get { return pedidos; } }

    public Cadete(int id, string nombre, string telefono)
    {
        this.id = id;
        this.nombre = nombre;
        this.telefono = telefono;
        //this.pedidos = new List<Pedido>();
    }

}