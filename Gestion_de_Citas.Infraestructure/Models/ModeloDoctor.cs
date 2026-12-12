public class ModeloDoctor : Contacto
{
    public int EspecialidadesId { get; set; }

    public ModeloDoctor() { }
    public ModeloDoctor(string nombre, int especialidadesId) : base(nombre)
    {
        EspecialidadesId = especialidadesId;
    }

    public override string ObtenerRol() => "Terapeuta";
}