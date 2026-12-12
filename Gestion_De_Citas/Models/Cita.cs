using System;

namespace Gestion_De_Citas.Models;

public enum EstadoCita { Programada, Completada, Cancelada }

public class Cita
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int DoctorId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Motivo { get; set; }
    public EstadoCita Estado { get; set; } = EstadoCita.Programada;
}