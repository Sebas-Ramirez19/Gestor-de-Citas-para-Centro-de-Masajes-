namespace Gestion_de_Citas.Application.Contract
{
    public interface IPagoService
    {
        Task<IEnumerable<PagosDto>> GetAllAsync();
        Task<IEnumerable<PagosDto>> GetByCitaAsync(int citaId);
        Task<PagosDto> GetByIdAsync(int Id);
        Task<PagosDto> AddAsync(CreatePagoDto dto);
        Task<PagosDto> UpdateAsync(UpdatePagoDto dto);
        Task DeleteAsync(int Id);
    }
}