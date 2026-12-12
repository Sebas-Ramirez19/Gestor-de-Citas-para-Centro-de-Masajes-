namespace Gestion_De_Citas.Application.Dtos.Doctor
{
    public class UpdateDoctorDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int EspecialidadesId { get; set; }
    }
}