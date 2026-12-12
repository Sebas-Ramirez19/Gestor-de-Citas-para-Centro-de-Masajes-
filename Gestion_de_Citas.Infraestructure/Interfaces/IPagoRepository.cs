namespace Gestion_de_Citas.Infraestructure.Interfaces
{
    public interface IPagoRepository
    {
        Task<IEnumerable<ModeloPagos>> GetAllAsync();
        Task<IEnumerable<ModeloPagos>> GetByCitaIdAsync(int citaId);
        Task<ModeloPagos?> GetByIdAsync(int Id);
        Task<ModeloPagos> AddAsync(ModeloPagos pago);
        Task UpdateAsync(ModeloPagos pago);
        Task DeleteAsync(int Id);
    }
}