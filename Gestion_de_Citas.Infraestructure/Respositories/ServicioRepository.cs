using Gestion_de_Citas.Infraestructure.Context;
using Gestion_de_Citas.Infraestructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gestion_de_Citas.Infraestructure.Repositories
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly ApplicationDbContext _context;

        public ServicioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ModeloServicio>> GetAllAsync()
        {
            return await _context.Servicios.ToListAsync();
        }

        public async Task<ModeloServicio?> GetByIdAsync(int Id)
        {
            return await _context.Servicios.FirstOrDefaultAsync(s => s.Id == Id);
        }

        public async Task<ModeloServicio> AddAsync(ModeloServicio servicio)
        {
            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();
            return servicio;
        }

        public async Task UpdateAsync(ModeloServicio servicio)
        {
            _context.Servicios.Update(servicio);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            var servicio = await _context.Servicios.FindAsync(Id);
            if (servicio != null)
            {
                _context.Servicios.Remove(servicio);
                await _context.SaveChangesAsync();
            }
        }
    }
}