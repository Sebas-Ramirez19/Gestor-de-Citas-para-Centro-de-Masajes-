public class CreateCitaDto
{
    public int PacienteId { get; set; }
    public int DoctorId { get; set; }
    public int ServicioId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Motivo { get; set; }
}