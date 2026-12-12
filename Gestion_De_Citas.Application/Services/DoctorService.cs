using Gestion_de_Citas.Application.Contract;
using Gestion_de_Citas.Infrastructure.Interfaces;
using Gestion_De_Citas.Application.Dtos.Doctor;

namespace Gestion_de_Citas.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repository;

        public DoctorService(IDoctorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync()
        {
            var lista = await _repository.GetAllAsync();
            return lista.Select(ToDto);
        }

        public async Task<DoctorDto> GetByIdAsync(int Id)
        {
            ValIdarId(Id);
            var model = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("El doctor no existe.");
         
           
            return ToDto(model);
        }

        public async Task<DoctorDto> AddAsync(CreateDoctorDto dto)
        {
            ValIdarNombre(dto.Nombre);
            if (dto.EspecialidadesId <= 0)
                throw new ArgumentException("Selecciona una especialidad.");

            var model = new ModeloDoctor
            {
                Nombre = dto.Nombre.Trim(),
                EspecialidadesId = dto.EspecialidadesId
            };

            var creado = await _repository.AddAsync(model);
            return ToDto(creado);
        }

        public async Task<DoctorDto> UpdateAsync(UpdateDoctorDto dto)
        {
            ValIdarId(dto.Id);
            ValIdarNombre(dto.Nombre);
            if (dto.EspecialidadesId <= 0)
                throw new ArgumentException("Selecciona una especialidad.");

            var model = await _repository.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("El doctor no existe.");

            model.Nombre = dto.Nombre.Trim();
            model.EspecialidadesId = dto.EspecialidadesId;

            await _repository.UpdateAsync(model);
            return ToDto(model);
        }

        public async Task DeleteAsync(int Id)
        {
            ValIdarId(Id);
            _ = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("El doctor no existe.");

            await _repository.DeleteAsync(Id);
        }

        // ---------- ValIdacione ----------
        private static void ValIdarId(int Id)
        {
            if (Id <= 0)
                throw new ArgumentException("El Id debe ser mayor que cero.");
        }

        private static void ValIdarNombre(string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (nombre.Trim().Length < 3)
                throw new ArgumentException("El nombre debe tener al menos 3 caracteres.");
            if (nombre.Trim().Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
        }

        // ---------- Mapeo Modelo -> Dto ----------
        private static DoctorDto ToDto(ModeloDoctor m) => new()
        {
            Id = m.Id,
            Nombre = m.Nombre,
            EspecialidadesId = m.EspecialidadesId
        };
    }
}
