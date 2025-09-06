public class Pedido
{
    private int numero;
    private string observacion;
    private Cliente cliente;
    private bool estado;
    private Cadete? cadete;

    public int Numero { get { return numero; } }
    public string Observacion { get { return observacion; } }
    public Cliente Cliente { get { return cliente; } }
    public bool Estado { get { return estado; } }

    public Cadete? Cadete { get { return cadete; } }

    public Pedido(int numero, string observacion, Cliente cliente)
    {
        this.numero = numero;
        this.observacion = observacion;
        this.cliente = cliente;
        this.estado = false;
        this.cadete = null;
    }

    public void CambiarEstado(bool nuevoEstado)
    {
        estado = nuevoEstado;
    }

    public void AsignarCadete(Cadete cadete)
    {
        this.cadete = cadete;
    }
}