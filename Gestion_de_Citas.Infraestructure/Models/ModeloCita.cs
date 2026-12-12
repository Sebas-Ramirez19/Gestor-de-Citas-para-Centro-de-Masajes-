public enum EstadoCita { Programada, Completada, Cancelada }

public class ModeloCita
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int DoctorId { get; set; }
    public int ServicioId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Motivo { get; set; }
    public EstadoCita Estado { get; set; } = EstadoCita.Programada;

    public ModeloCita() { }

    public ModeloCita(int pacienteId, int doctorId, int servicioId, DateTime fecha, string? motivo = null)
    {
        PacienteId = pacienteId;
        DoctorId = doctorId;
        ServicioId = servicioId;
        Fecha = fecha;
        Motivo = motivo;
    }

    public void Completar() => Estado = EstadoCita.Completada;
    public void Cancelar() => Estado = EstadoCita.Cancelada;

    public void Reprogramar(DateTime nuevaFecha)
    {
        Fecha = nuevaFecha;
    }

    public void Reprogramar(DateTime nuevaFecha, string nuevoMotivo)
    {
        Fecha = nuevaFecha;
        Motivo = nuevoMotivo;
    }
}