using Gestion_de_Citas.domain;
using Gestion_de_Citas.Infraestructure;
using Microsoft.EntityFrameworkCore;

namespace Gestion_de_Citas.Infraestructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ModeloDoctor> Doctor { get; set; }
        public DbSet<ModeloEspecialidad> Especialidades { get; set; }
        public DbSet<ModeloCita> Cita { get; set; }
        public DbSet<ModeloPaciente> Pacientes { get; set; }
        public DbSet<ModeloUsuario> Usuarios { get; set; }

        public DbSet<ModeloServicio> Servicios { get; set; }

        public DbSet<ModeloPagos> Pagos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ModeloPagos>().ToTable("Pagos");
            modelBuilder.Entity<ModeloPagos>().Property(p => p.Monto).HasPrecision(10, 2);

            modelBuilder.Entity<ModeloPagos>()
                .HasOne<ModeloCita>().WithMany()
                .HasForeignKey(p => p.CitaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ModeloServicio>().ToTable("Servicios");
            modelBuilder.Entity<ModeloServicio>().Property(s => s.Nombre).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<ModeloServicio>().Property(s => s.Precio).HasPrecision(10, 2);

            modelBuilder.Entity<ModeloUsuario>().ToTable("Usuarios");
            modelBuilder.Entity<ModeloUsuario>().Property(u => u.NombreUsuario).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<ModeloUsuario>().HasIndex(u => u.NombreUsuario).IsUnique();

            modelBuilder.Entity<ModeloDoctor>().ToTable("Doctores");
            modelBuilder.Entity<ModeloEspecialidad>().ToTable("Especialidades");
            modelBuilder.Entity<ModeloPaciente>().ToTable("Pacientes");
            modelBuilder.Entity<ModeloCita>().ToTable("Citas");

            modelBuilder.Entity<ModeloDoctor>().Property(d => d.Nombre).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<ModeloEspecialidad>().Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<ModeloPaciente>().Property(p => p.Nombre).HasMaxLength(100).IsRequired();

            modelBuilder.Entity<ModeloCita>().Property(c => c.Fecha).HasColumnType("datetime2(7)");
            modelBuilder.Entity<ModeloCita>().Property(c => c.Motivo).HasMaxLength(250);

            modelBuilder.Entity<ModeloDoctor>()
                .HasOne<ModeloEspecialidad>().WithMany()
                .HasForeignKey(d => d.EspecialidadesId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ModeloCita>()
                .HasOne<ModeloPaciente>().WithMany()
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ModeloCita>()
                .HasOne<ModeloDoctor>().WithMany()
                .HasForeignKey(c => c.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ModeloCita>()
           .HasOne<ModeloServicio>().WithMany()
           .HasForeignKey(c => c.ServicioId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}