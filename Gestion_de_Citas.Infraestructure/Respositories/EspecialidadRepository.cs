using Gestion_de_Citas.Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Gestion_de_Citas.domain;
using Gestion_de_Citas.Infrastructure.Interfaces;



namespace Gestion_de_Citas.Infraestructure.Repositories

{

    public class EspecialIdadRepository : IEspecialidadRepository
    {

        private readonly ApplicationDbContext _context;


        public EspecialIdadRepository(ApplicationDbContext context)

        {

            _context = context;

        }

        public async Task<IEnumerable<ModeloEspecialidad>> GetAllAsync()
        {
            return await _context.Especialidades.ToListAsync();
        }

        public async Task<ModeloEspecialidad?> GetByIdAsync(int Id)
        {
            return await _context.Especialidades.FirstOrDefaultAsync(a => a.EspecialidadesId == Id);
        }

        public async Task<ModeloEspecialidad> AddAsync(ModeloEspecialidad especialidades)
        {
            _context.Especialidades.Add(especialidades);
            await _context.SaveChangesAsync();
            return especialidades;
        }

        public async Task UpdateAsync(ModeloEspecialidad especialidades)
        {
            _context.Especialidades.Update(especialidades);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            var especialidades = await _context.Especialidades.FindAsync(Id);
            if (especialidades != null)
            {
                _context.Especialidades.Remove(especialidades);
                await _context.SaveChangesAsync();
            }
        }
    }
}