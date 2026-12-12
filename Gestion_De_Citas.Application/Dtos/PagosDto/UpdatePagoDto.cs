public class UpdatePagoDto
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public MetodoPagos Metodo { get; set; }
    public EstadoPagos Estado { get; set; }
}