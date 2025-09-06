public class Cliente
{
    private string nombre;
    private string direccion;
    private string telefono;

    public string Nombre{ get {return nombre;} }

    public string Direccion{ get {return direccion;} }
    public string Telefono{ get { return telefono;} }

    public Cliente(string nombre, string direccion, string telefono)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
    }

    public string VerDireccionCliente()
    {
        return direccion;
    }

    public string VerDatosCliente()
    {
        return $"Cliente: {nombre}, Telefono: {telefono}, Direccion: {direccion}";
    }
}