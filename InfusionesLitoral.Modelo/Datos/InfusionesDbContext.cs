using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class InfusionesDbContext : DbContext
{
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Concepto> Conceptos => Set<Concepto>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<Liquidacion> Liquidaciones => Set<Liquidacion>();
    public DbSet<LiquidacionDetalle> LiquidacionDetalles => Set<LiquidacionDetalle>();
    public DbSet<Feriado> Feriados => Set<Feriado>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=InfusionesLitoralDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Area>(e =>
        {
            e.ToTable("Areas");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(60).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(60).IsRequired();
            e.Property(x => x.SueldoBase).HasPrecision(18, 2);
            e.HasIndex(x => new { x.AreaId, x.Nombre }).IsUnique();
            e.HasOne(x => x.Area)
                .WithMany(a => a.Roles)
                .HasForeignKey(x => x.AreaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Empleado>(e =>
        {
            e.ToTable("Empleados");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(60).IsRequired();
            e.Property(x => x.Apellido).HasMaxLength(60).IsRequired();
            e.Property(x => x.FechaIngreso).HasColumnType("date");
            e.HasIndex(x => x.Legajo).IsUnique();
            e.HasIndex(x => x.Dni).IsUnique();
            e.HasOne(x => x.Rol)
                .WithMany(r => r.Empleados)
                .HasForeignKey(x => x.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Concepto>(e =>
        {
            e.ToTable("Conceptos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Descripcion).HasMaxLength(80).IsRequired();
            e.Property(x => x.Importe).HasPrecision(18, 2);
            e.Property(x => x.Tipo).HasConversion<int>();
            e.HasIndex(x => x.Descripcion).IsUnique();
        });

        modelBuilder.Entity<Asistencia>(e =>
        {
            e.Property(a => a.Fecha).HasColumnType("date");
            e.HasIndex(a => new { a.EmpleadoId, a.Fecha }).IsUnique();

            e.HasOne(a => a.Empleado)
                .WithMany()
                .HasForeignKey(a => a.EmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Liquidacion>(e =>
        {
            e.Property(l => l.FechaLiquidacion).HasColumnType("date");
            e.Property(l => l.SueldoBase).HasPrecision(18, 2);
            e.Property(l => l.TotalAdicionales).HasPrecision(18, 2);
            e.Property(l => l.TotalHorasExtras).HasPrecision(18, 2);
            e.Property(l => l.TotalDeducciones).HasPrecision(18, 2);
            e.Property(l => l.TotalDescuentosDemora).HasPrecision(18, 2);
            e.Property(l => l.SueldoNeto).HasPrecision(18, 2);

            e.HasIndex(l => new { l.EmpleadoId, l.Anio, l.Mes }).IsUnique();

            e.HasOne(l => l.Empleado)
                .WithMany()
                .HasForeignKey(l => l.EmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LiquidacionDetalle>(e =>
        {
            e.Property(d => d.Descripcion).HasMaxLength(120).IsRequired();
            e.Property(d => d.Importe).HasPrecision(18, 2);

            e.HasOne(d => d.Liquidacion)
                .WithMany(l => l.Detalles)
                .HasForeignKey(d => d.LiquidacionId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(d => d.Concepto)
                .WithMany()
                .HasForeignKey(d => d.ConceptoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Feriado>(e =>
        {
            e.Property(f => f.Fecha).HasColumnType("date");
            e.Property(f => f.Descripcion).HasMaxLength(100).IsRequired();
            e.HasIndex(f => f.Fecha).IsUnique();
        });
    }
}
