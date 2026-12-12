using Gestion_de_Citas.Application.Contract;
using Gestion_de_Citas.Infraestructure.Interfaces;
using Gestion_de_Citas.Infrastructure.Interfaces;

namespace Gestion_de_Citas.Application.Services
{
    public class PagosService : IPagoService
    {
        private readonly IPagoRepository _repository;
        private readonly ICitaRepository _citaRepository;
        private readonly IServicioRepository _servicioRepository;

        public PagosService(
            IPagoRepository repository,
            ICitaRepository citaRepository,
            IServicioRepository servicioRepository)
        {
            _repository = repository;
            _citaRepository = citaRepository;
            _servicioRepository = servicioRepository;
        }

        public async Task<IEnumerable<PagosDto>> GetAllAsync()
        {
            var lista = await _repository.GetAllAsync();
            return lista.Select(ToDto);
        }

        public async Task<IEnumerable<PagosDto>> GetByCitaAsync(int citaId)
        {
            ValidarId(citaId);
            var lista = await _repository.GetByCitaIdAsync(citaId);
            return lista.Select(ToDto);
        }

        public async Task<PagosDto> GetByIdAsync(int Id)
        {
            ValidarId(Id);
            var model = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("El pago no existe.");
            return ToDto(model);
        }

        public async Task<PagosDto> AddAsync(CreatePagoDto dto)
        {
            await ValidarPago(dto.CitaId, dto.Monto, null);

            var model = new ModeloPagos(dto.CitaId, dto.Monto, dto.Metodo);
            var creado = await _repository.AddAsync(model);
            return ToDto(creado);
        }

        public async Task<PagosDto> UpdateAsync(UpdatePagoDto dto)
        {
            ValidarId(dto.Id);

            var model = await _repository.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("El pago no existe.");

            await ValidarPago(dto.CitaId, dto.Monto, dto.Id);

            model.CitaId = dto.CitaId;
            model.Monto = dto.Monto;
            model.Metodo = dto.Metodo;
            model.Estado = dto.Estado;

            await _repository.UpdateAsync(model);
            return ToDto(model);
        }

        public async Task DeleteAsync(int Id)
        {
            ValidarId(Id);
            _ = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("El pago no existe.");

            await _repository.DeleteAsync(Id);
        }

        // ---------- Validaciones ----------
        private static void ValidarId(int Id)
        {
            if (Id <= 0) throw new ArgumentException("El Id debe ser mayor que cero.");
        }

        // idPagoActual: se excluye de la suma cuando se está editando ese mismo pago
        private async Task ValidarPago(int citaId, decimal monto, int? idPagoActual)
        {
            ValidarId(citaId);
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor que cero.");

            var cita = await _citaRepository.GetByIdAsync(citaId)
                ?? throw new KeyNotFoundException("La cita no existe.");

            if (cita.Estado == EstadoCita.Cancelada)
                throw new ArgumentException("No se puede registrar un pago en una cita cancelada.");

            var servicio = await _servicioRepository.GetByIdAsync(cita.ServicioId)
                ?? throw new KeyNotFoundException("El servicio de la cita no existe.");

            var previos = await _repository.GetByCitaIdAsync(citaId);
            var yaPagado = previos.Where(p => p.Id != idPagoActual).Sum(p => p.Monto);

            if (yaPagado + monto > servicio.Precio)
                throw new ArgumentException(
                    $"El pago supera lo que falta por cobrar ({servicio.Precio - yaPagado}).");
        }

        // ---------- Mapeo ----------
        private static PagosDto ToDto(ModeloPagos m) => new()
        {
            Id = m.Id,
            CitaId = m.CitaId,
            Monto = m.Monto,
            Fecha = m.Fecha,
            Metodo = m.Metodo,
            Estado = m.Estado
        };
    }
}