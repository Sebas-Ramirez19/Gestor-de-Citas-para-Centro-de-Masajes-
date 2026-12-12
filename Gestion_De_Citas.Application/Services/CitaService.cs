using Gestion_de_Citas.Application.Contract;
using Gestion_de_Citas.Infraestructure.Interfaces;
using Gestion_de_Citas.Infrastructure.Interfaces;
using Gestion_De_Citas.Application.Dtos.Citas;

namespace Gestion_de_Citas.Application.Services
{
    public class CitaService : ICitaService
    {
        private readonly ICitaRepository _repository;
        private readonly IServicioRepository _servicioRepository;

        public CitaService(ICitaRepository repository, IServicioRepository servicioRepository)
        {
            _repository = repository;
            _servicioRepository = servicioRepository;
        }

        public async Task<IEnumerable<CitaDto>> GetAllAsync()
        {
            var lista = await _repository.GetAllAsync();
            return lista.Select(ToDto);
        }

        public async Task<CitaDto> GetByIdAsync(int Id)
        {
            ValidarId(Id);
            var model = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("La cita no existe.");
            return ToDto(model);
        }

        public async Task<CitaDto> AddAsync(CreateCitaDto dto)
        {
            ValidarCita(dto.PacienteId, dto.DoctorId, dto.ServicioId, dto.Fecha);
            await ValidarDisponibilidad(dto.DoctorId, dto.ServicioId, dto.Fecha, null);

            var model = new ModeloCita
            {
                PacienteId = dto.PacienteId,
                DoctorId = dto.DoctorId,
                ServicioId = dto.ServicioId,
                Fecha = dto.Fecha,
                Motivo = dto.Motivo?.Trim()
            };
            var creado = await _repository.AddAsync(model);
            return ToDto(creado);
        }

        public async Task<CitaDto> UpdateAsync(UpdateCItaDto dto)
        {
            ValidarId(dto.Id);
            ValidarCita(dto.PacienteId, dto.DoctorId, dto.ServicioId, dto.Fecha);
            if (dto.Estado != EstadoCita.Cancelada)
                await ValidarDisponibilidad(dto.DoctorId, dto.ServicioId, dto.Fecha, dto.Id);

            var model = await _repository.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("La cita no existe.");

            model.PacienteId = dto.PacienteId;
            model.DoctorId = dto.DoctorId;
            model.ServicioId = dto.ServicioId;
            model.Fecha = dto.Fecha;
            model.Motivo = dto.Motivo?.Trim();
            model.Estado = dto.Estado;

            await _repository.UpdateAsync(model);
            return ToDto(model);
        }

        public async Task DeleteAsync(int Id)
        {
            ValidarId(Id);
            _ = await _repository.GetByIdAsync(Id)
                ?? throw new KeyNotFoundException("La cita no existe.");

            await _repository.DeleteAsync(Id);
        }

        // ---------- Validaciones ----------
        private static void ValidarId(int Id)
        {
            if (Id <= 0) throw new ArgumentException("El Id debe ser mayor que cero.");
        }

        private static void ValidarCita(int pacienteId, int doctorId, int servicioId, DateTime fecha)
        {
            if (pacienteId <= 0) throw new ArgumentException("Selecciona un cliente.");
            if (doctorId <= 0) throw new ArgumentException("Selecciona un terapeuta.");
            if (servicioId <= 0) throw new ArgumentException("Selecciona un servicio.");
            if (fecha == default) throw new ArgumentException("La fecha de la cita es obligatoria.");
        }

        // Una cita ocupa al terapeuta desde su inicio hasta inicio + duración del servicio
        private async Task ValidarDisponibilidad(int doctorId, int servicioId, DateTime inicio, int? idCitaActual)
        {
            var servicio = await _servicioRepository.GetByIdAsync(servicioId)
                ?? throw new KeyNotFoundException("El servicio no existe.");
            var fin = servicio.CalcularFin(inicio);

            var citasDelTerapeuta = await _repository.GetByDoctorIdAsync(doctorId);
            foreach (var otra in citasDelTerapeuta)
            {
                // No se compara con sí misma ni con las canceladas
                if (otra.Id == idCitaActual || otra.Estado == EstadoCita.Cancelada) continue;

                var servicioOtra = await _servicioRepository.GetByIdAsync(otra.ServicioId);
                if (servicioOtra == null) continue;
                var finOtra = servicioOtra.CalcularFin(otra.Fecha);

                if (inicio < finOtra && otra.Fecha < fin)
                    throw new ArgumentException(
                        $"El terapeuta ya tiene una cita de {otra.Fecha:HH:mm} a {finOtra:HH:mm} ese día.");
            }
        }

        // ---------- Mapeo ----------
        private static CitaDto ToDto(ModeloCita m) => new()
        {
            Id = m.Id,
            PacienteId = m.PacienteId,
            DoctorId = m.DoctorId,
            ServicioId = m.ServicioId,
            Fecha = m.Fecha,
            Motivo = m.Motivo,
            Estado = m.Estado
        };
    }
}