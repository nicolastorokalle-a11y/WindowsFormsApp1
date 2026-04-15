using WindowsFormsApp1;

public class Adquisicion
{
    public Cliente Cliente { get; set; }
    public Servicio Servicio { get; set; }
    public string Estado { get; set; }
    public string Sede { get; set; }

    public string NombreCliente => Cliente?.Nombre;
    public string NombreServicio => Servicio?.Nombre;
}