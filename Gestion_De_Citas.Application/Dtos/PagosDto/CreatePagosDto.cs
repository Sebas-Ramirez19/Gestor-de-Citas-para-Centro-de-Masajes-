public class CreatePagoDto
{
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public MetodoPagos Metodo { get; set; }
}