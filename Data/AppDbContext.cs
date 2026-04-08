using ControlIngresosEgresos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlIngresosEgresos.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Persona> Personas => Set<Persona>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<TipoMovimiento> TipoMovimientos => Set<TipoMovimiento>();
        public DbSet<Movimiento> Movimientos => Set<Movimiento>();
        public DbSet<Comprobante> Comprobantes => Set<Comprobante>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Movimiento>()
                .Property(x => x.Monto)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Movimiento>()
                .HasOne(x => x.UsuarioRegistrador)
                .WithMany(x => x.MovimientosRegistrados)
                .HasForeignKey(x => x.IdUsuarioRegistrador)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movimiento>()
                .HasOne(x => x.Usuario)
                .WithMany(x => x.MovimientosAsociados)
                .HasForeignKey(x => x.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasCheckConstraint("CK_Usuario_Rol", "Rol IN ('Administrador','Tesorero','Miembro')");

            modelBuilder.Entity<Movimiento>()
                .HasCheckConstraint("CK_Movimiento_Monto", "Monto > 0");

            modelBuilder.Entity<Movimiento>()
                .HasCheckConstraint("CK_Movimiento_Estado", "Estado IN ('Pendiente','Pagado','Anulado')");

            modelBuilder.Entity<Movimiento>()
                .HasIndex(x => x.FechaMovimiento)
                .HasDatabaseName("IX_Movimiento_FechaMovimiento");

            modelBuilder.Entity<Movimiento>()
                .HasIndex(x => x.IdCategoria)
                .HasDatabaseName("IX_Movimiento_IdCategoria");

            modelBuilder.Entity<Movimiento>()
                .HasIndex(x => x.IdUsuario)
                .HasDatabaseName("IX_Movimiento_IdUsuario");

            modelBuilder.Entity<Movimiento>()
                .HasIndex(x => x.IdTipoMovimiento)
                .HasDatabaseName("IX_Movimiento_IdTipoMovimiento");

            modelBuilder.Entity<Movimiento>()
                .HasIndex(x => x.Estado)
                .HasDatabaseName("IX_Movimiento_Estado");

            modelBuilder.Entity<Movimiento>()
                .HasIndex(x => x.CreatedAt)
                .HasDatabaseName("IX_Movimiento_CreatedAt");

            modelBuilder.Entity<Categoria>()
                .HasIndex(x => x.Estado)
                .HasDatabaseName("IX_Categoria_Estado");
        }
    }
}