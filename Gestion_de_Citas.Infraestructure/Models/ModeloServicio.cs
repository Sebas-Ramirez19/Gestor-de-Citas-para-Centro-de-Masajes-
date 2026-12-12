public class ModeloServicio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int DuracionMinutos { get; set; }
    public decimal Precio { get; set; }

    public ModeloServicio() { }

    public ModeloServicio(string nombre, int duracionMinutos, decimal precio)
    {
        Nombre = nombre;
        DuracionMinutos = duracionMinutos;
        Precio = precio;
    }

    // Calcula cuándo termina una cita que empieza en "inicio"
    public DateTime CalcularFin(DateTime inicio) => inicio.AddMinutes(DuracionMinutos);
}