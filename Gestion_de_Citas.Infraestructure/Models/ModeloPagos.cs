public enum MetodoPagos { Efectivo, Tarjeta, Transferencia } // decimos que aqui recibe 
public enum EstadoPagos { Pendiente, Pagado }

public class ModeloPagos
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public MetodoPagos Metodo { get; set; }
    public EstadoPagos Estado { get; set; } = EstadoPagos.Pendiente;

    public ModeloPagos() { }

    public ModeloPagos(int citaId, decimal monto, MetodoPagos   metodo)
    {
        CitaId = citaId;
        Monto = monto;
        Metodo = metodo;
        Fecha = DateTime.Now;
    }

    public void MarcarPagado() => Estado = EstadoPagos.Pagado;
}