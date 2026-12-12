public abstract class Contacto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";

    protected Contacto() { }
    protected Contacto(string nombre) => Nombre = nombre;

    public abstract string ObtenerRol();
}