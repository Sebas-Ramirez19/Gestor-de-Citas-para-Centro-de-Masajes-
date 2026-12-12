public class ModeloPaciente : Contacto
{
    public ModeloPaciente() { }
    public ModeloPaciente(string nombre) : base(nombre) { }

    public override string ObtenerRol() => "Cliente";
}