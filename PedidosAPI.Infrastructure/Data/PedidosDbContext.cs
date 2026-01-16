using Microsoft.EntityFrameworkCore;
using PedidosAPI.Domain.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PedidosAPI.Infrastructure.Data;

public class PedidosDbContext : DbContext
{
    public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options)
    {
    }

    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Pedidos
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.NumeroPedido)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(e => e.NumeroPedido)
                .IsUnique();

            entity.Property(e => e.Cliente)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.Total)
                .HasPrecision(10, 2);

            entity.Property(e => e.Estado)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Registrado");

            entity.Property(e => e.EsActivo)
                .HasDefaultValue(true);

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configuración de Usuarios
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.NombreCompleto)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.PasswordHash)
                .IsRequired();

            entity.Property(e => e.Rol)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("User");

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Datos de prueba
        var usuarioId = 1;
        var usuarioAdmin = 2;

        // Password de prueba: Password123! (hasheado con bcrypt)
        var passwordHashUser = BCrypt.Net.BCrypt.HashPassword("Password123!");
        var passwordHashAdmin = BCrypt.Net.BCrypt.HashPassword("Admin123!");

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = usuarioId,
                Email = "user@email.com",
                NombreCompleto = "Usuario Prueba",
                PasswordHash = passwordHashUser,
                Rol = "User",
                EsActivo = true,
                FechaCreacion = DateTime.UtcNow
            },
            new Usuario
            {
                Id = usuarioAdmin,
                Email = "admin@email.com",
                NombreCompleto = "Admin Prueba",
                PasswordHash = passwordHashAdmin,
                Rol = "Admin",
                EsActivo = true,
                FechaCreacion = DateTime.UtcNow
            }
        );

        modelBuilder.Entity<Pedido>().HasData(
            new Pedido
            {
                Id = 1,
                NumeroPedido = "PED-001",
                Cliente = "Juan Pérez",
                Fecha = DateTime.UtcNow.AddDays(-5),
                Total = 250.75m,
                Estado = "Completado",
                EsActivo = true,
                CreadoPor = "user@email.com",
                FechaCreacion = DateTime.UtcNow.AddDays(-5)
            },
            new Pedido
            {
                Id = 2,
                NumeroPedido = "PED-002",
                Cliente = "María García",
                Fecha = DateTime.UtcNow.AddDays(-2),
                Total = 500.00m,
                Estado = "Procesando",
                EsActivo = true,
                CreadoPor = "user@email.com",
                FechaCreacion = DateTime.UtcNow.AddDays(-2)
            }
        );
    }
}