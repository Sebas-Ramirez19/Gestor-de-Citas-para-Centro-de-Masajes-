
using System.ComponentModel.DataAnnotations;

public class ModeloEspecialidad
{
    [Key]
    public int EspecialidadesId { get; set; }   // usa el nombre real que tengas


    [Required]
    public string Nombre { get; set; } = "";
}


