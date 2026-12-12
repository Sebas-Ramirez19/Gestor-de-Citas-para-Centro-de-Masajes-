using Gestion_de_Citas.domain;


namespace Gestion_de_Citas.Infrastructure.Interfaces

{

    public interface IEspecialidadRepository
    {

        Task<IEnumerable<ModeloEspecialidad>> GetAllAsync();

        Task<ModeloEspecialidad ?> GetByIdAsync(int Id);

        Task<ModeloEspecialidad> AddAsync(ModeloEspecialidad especialidades );

        Task UpdateAsync(ModeloEspecialidad especialidades);

        Task DeleteAsync(int Id);

    }

}