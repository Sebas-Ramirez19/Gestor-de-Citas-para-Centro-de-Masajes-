namespace Gestion_de_Citas.Infraestructure.Interfaces
{
    public interface IServicioRepository
    {
        Task<IEnumerable<ModeloServicio>> GetAllAsync();
        Task<ModeloServicio?> GetByIdAsync(int Id);
        Task<ModeloServicio> AddAsync(ModeloServicio servicio);
        Task UpdateAsync(ModeloServicio servicio);
        Task DeleteAsync(int Id);
    }
}