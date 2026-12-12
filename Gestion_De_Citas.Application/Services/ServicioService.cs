using Gestion_de_Citas.Application.Contract;
using Gestion_de_Citas.Infraestructure.Interfaces;

namespace Gestion_de_Citas.Application.Services
{
    public class ServicioService : IServicioService
    {
        private readonly IServicioRepository _repository;

        public ServicioService(IServicioRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ServicioDto>> GetAllAsync()
        {
            var lista = await _repository.GetAllAsync();
            return lista.Select(ToDto);
        }

        public async Task<ServicioDto> GetByIdAsync(int Id)
        {
            ValidarId(Id);
            var model = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("El servicio no existe.");
            return ToDto(model);
        }

        public async Task<ServicioDto> AddAsync(CreateServicioDto dto)
        {
            ValidarServicio(dto.Nombre, dto.DuracionMinutos, dto.Precio);

            var model = new ModeloServicio(dto.Nombre.Trim(), dto.DuracionMinutos, dto.Precio);
            var creado = await _repository.AddAsync(model);
            return ToDto(creado);
        }

        public async Task<ServicioDto> UpdateAsync(UpdateServicioDto dto)
        {
            ValidarId(dto.Id);
            ValidarServicio(dto.Nombre, dto.DuracionMinutos, dto.Precio);

            var model = await _repository.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("El servicio no existe.");

            model.Nombre = dto.Nombre.Trim();
            model.DuracionMinutos = dto.DuracionMinutos;
            model.Precio = dto.Precio;

            await _repository.UpdateAsync(model);
            return ToDto(model);
        }

        public async Task DeleteAsync(int Id)
        {
            ValidarId(Id);
            _ = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("El servicio no existe.");

            await _repository.DeleteAsync(Id);
        }

        // ---------- Validaciones ----------
        private static void ValidarId(int Id)
        {
            if (Id <= 0) throw new ArgumentException("El Id debe ser mayor que cero.");
        }

        private static void ValidarServicio(string nombre, int duracionMinutos, decimal precio)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del servicio es obligatorio.");
            if (nombre.Trim().Length > 100)
                throw new ArgumentException("El nombre no puede superar 100 caracteres.");
            if (duracionMinutos <= 0)
                throw new ArgumentException("La duración debe ser mayor que cero.");
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
        }

        // ---------- Mapeo ----------
        private static ServicioDto ToDto(ModeloServicio m) => new()
        {
            Id = m.Id,
            Nombre = m.Nombre,
            DuracionMinutos = m.DuracionMinutos,
            Precio = m.Precio
        };
    }
}