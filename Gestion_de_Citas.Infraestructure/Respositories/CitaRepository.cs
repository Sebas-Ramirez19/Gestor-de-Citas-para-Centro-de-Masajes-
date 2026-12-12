using Gestion_de_Citas.Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Gestion_de_Citas.domain;
using Gestion_de_Citas.Infrastructure.Interfaces;

namespace Gestion_de_Citas.Infraestructure.Repositories

{

    public class CitaRepository : ICitaRepository
    {

        private readonly ApplicationDbContext _context;


        public CitaRepository(ApplicationDbContext context)

        {

            _context = context;

        }

        public async Task<IEnumerable<ModeloCita>> GetAllAsync()
        {
            return await _context.Cita.ToListAsync();
        }


        public async Task<ModeloCita?> GetByIdAsync(int Id)
        {
            return await _context.Cita.FirstOrDefaultAsync(c => c.Id == Id);
        }


        public async Task<ModeloCita> AddAsync(ModeloCita cita)

        {

            _context.Cita.Add(cita);

            await _context.SaveChangesAsync();

            return cita;

        }


        public async Task UpdateAsync(ModeloCita cita)

        {

            _context.Cita.Update(cita);

            await _context.SaveChangesAsync();

        }


        public async Task DeleteAsync(int Id)
        {
            var cita = await _context.Cita.FindAsync(Id);

            if (cita == null)
                throw new KeyNotFoundException("La cita no existe.");

            bool tienePagos = await _context.Pagos.AnyAsync(p => p.CitaId == Id);

            if (tienePagos)
                throw new InvalidOperationException(
                    "Esta cita no puede ser eliminada porque está pagada o tiene un pago pendiente.");

            _context.Cita.Remove(cita);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<ModeloCita>> GetByDoctorIdAsync(int doctorId)
        {
            return await _context.Cita.Where(c => c.DoctorId == doctorId).ToListAsync();
        }






    }

}