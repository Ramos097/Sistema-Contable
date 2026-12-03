using Microsoft.EntityFrameworkCore;
using Sistema_Contable.Models.Entities;

namespace Sistema_Contable.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }
        public DbSet<FacturaMedioPago> FacturaMediosPago { get; set; }
        public DbSet<ConfiguracionCorreo> ConfiguracionesCorreo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar la relación Empresa -> Facturas
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Empresa)
                .WithMany(e => e.Facturas)
                .HasForeignKey(f => f.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar la relación Factura -> Detalles
            modelBuilder.Entity<DetalleFactura>()
                .HasOne(d => d.Factura)
                .WithMany(f => f.Detalles)
                .HasForeignKey(d => d.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar la relación Factura -> Medios de Pago
            modelBuilder.Entity<FacturaMedioPago>()
                .HasOne(m => m.Factura)
                .WithMany(f => f.MediosPago)
                .HasForeignKey(m => m.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar la relación Empresa -> Categorías
            modelBuilder.Entity<Categoria>()
                .HasOne(c => c.Empresa)
                .WithMany(e => e.Categorias)
                .HasForeignKey(c => c.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Auto-relación de Categorías (padre -> hijos)
            modelBuilder.Entity<Categoria>()
                .HasOne(c => c.Padre)
                .WithMany(c => c.SubCategorias)
                .HasForeignKey(c => c.PadreId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relación Empresa -> Usuarios
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Empresa)
                .WithMany(e => e.Usuarios)
                .HasForeignKey(u => u.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Empresa -> Configuración Correo
            modelBuilder.Entity<ConfiguracionCorreo>()
                .HasOne(cc => cc.Empresa)
                .WithMany()
                .HasForeignKey(cc => cc.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}