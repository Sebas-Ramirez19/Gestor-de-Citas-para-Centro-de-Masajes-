namespace Gestion_de_Citas.Application.Contract
{
    public interface IServicioService
    {
        Task<IEnumerable<ServicioDto>> GetAllAsync();
        Task<ServicioDto> GetByIdAsync(int Id);
        Task<ServicioDto> AddAsync(CreateServicioDto dto);
        Task<ServicioDto> UpdateAsync(UpdateServicioDto dto);
        Task DeleteAsync(int Id);
    }
}