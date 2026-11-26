using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class InfusionesDbContext : DbContext
{
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Concepto> Conceptos => Set<Concepto>();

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
    }
}
