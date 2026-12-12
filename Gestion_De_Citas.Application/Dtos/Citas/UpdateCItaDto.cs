namespace Gestion_De_Citas.Application.Dtos.Citas
{
    public class UpdateCItaDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int DoctorId { get; set; }
        public int ServicioId { get; set; }
        public DateTime Fecha { get; set; }
        public string? Motivo { get; set; }
        public EstadoCita Estado { get; set; }
    }
}