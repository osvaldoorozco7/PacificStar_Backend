using Microsoft.EntityFrameworkCore;
using PacificStarBackend.DTO;
using PacificStarBackend.Models;

namespace PacificStarBackend.Data
{
    public class PacificStarDbContext : DbContext
    {
        public PacificStarDbContext(DbContextOptions<PacificStarDbContext> options)
            : base(options)
        {
        }

        public DbSet<Unidad> Unidades { get; set; }

        public DbSet<Bitacora> Bitacoras { get; set; }

        public DbSet<ServicioMotor> ServiciosMotor { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Unidad>(entity =>
            {
                entity.HasKey(u => u.NumeroUnidad);

                entity.ToTable("unidades");

                entity.Property(u => u.NumeroUnidad)
                    .HasColumnName("numero_unidad")
                    .ValueGeneratedNever();

                entity.Property(u => u.HorasMotor)
                    .HasColumnName("horas_motor");

                entity.Property(u => u.Modelo)
                    .HasColumnName("modelo");

                entity.Property(u => u.Active)
                    .HasColumnName("active");

                entity.Property(u => u.UltimoServicio)
                    .HasColumnName("ultimo_servicio");

                entity.Property(u => u.FechaUltimoServicio)
                    .HasColumnName("fecha_servicio");
            });


            modelBuilder.Entity<Bitacora>(entity =>
            {
                entity.ToTable("bitacoras");

                entity.HasKey(b => b.Id);

                entity.Property(b => b.Id)
                    .UseIdentityColumn(1, 1);


                entity.Property(b => b.Fecha)
                    .HasColumnType("datetime2");


                entity.Property(b => b.HoraEncendido)
                    .HasColumnType("datetime2");


                entity.Property(b => b.TempInicial)
                    .HasPrecision(5, 2);


                entity.Property(b => b.TempFinal)
                    .HasPrecision(5, 2);

                entity.Property(b => b.HorasMotor)
                .HasColumnName("horas_motor");

                entity.Property(b => b.NivelCombustible)
                    .HasPrecision(5, 2);


                entity.HasOne(b => b.Unidad)
                    .WithMany(u => u.Bitacoras)
                    .HasForeignKey(b => b.NumeroUnidad);
            });

            modelBuilder.Entity<ServicioMotor>(entity =>
            {
                entity.HasKey(s => s.id);

                entity.ToTable("servicios");

                entity.Property(s => s.id)
                .HasColumnName("servicio_id");

                entity.Property(s => s.NumeroUnidad)
                .HasColumnName("unidad_id")
                .ValueGeneratedNever();

                entity.Property(s => s.HorasServicio)
                .HasColumnName("horas_motor");

                entity.Property(s => s.FechaServicio)
                .HasColumnName("fecha_servicio");
            });
        }
    }
}
