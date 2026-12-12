using Gestion_de_Citas.Infraestructure.Context;
using Gestion_de_Citas.Infraestructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gestion_de_Citas.Infraestructure.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public PagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ModeloPagos>> GetAllAsync()
        {
            return await _context.Pagos.ToListAsync();
        }

        public async Task<IEnumerable<ModeloPagos>> GetByCitaIdAsync(int citaId)
        {
            return await _context.Pagos.Where(p => p.CitaId == citaId).ToListAsync();
        }

        public async Task<ModeloPagos?> GetByIdAsync(int Id)
        {
            return await _context.Pagos.FirstOrDefaultAsync(p => p.Id == Id);
        }

        public async Task<ModeloPagos> AddAsync(ModeloPagos  pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public async Task UpdateAsync(ModeloPagos pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            var pago = await _context.Pagos.FindAsync(Id);
            if (pago != null)
            {
                _context.Pagos.Remove(pago);
                await _context.SaveChangesAsync();
            }
        }
    }
}