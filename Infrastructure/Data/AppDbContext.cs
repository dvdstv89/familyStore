using Entidades.Entities.Atributos;
using Entidades.Entities.Catalogo;
using Entidades.Entities.Consignacion;
using Entidades.Entities.DetalleServicio;
using Entidades.Entities.Finanzas;
using Entidades.Entities.Inventario;
using Entidades.Entities.Operaciones;
using Entidades.Entities.Personas;
using Entidades.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace Datos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // =========================
        // 🧩 DbSets
        // =========================

        public DbSet<Persona> Personas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<CategoriaAtributo> CategoriaAtributos { get; set; }

        public DbSet<Item> Items { get; set; }

        public DbSet<Tag> Tags { get; set; }
        public DbSet<ItemTag> ItemTags { get; set; }

        public DbSet<ValorAtributoItem> ValorAtributoItem { get; set; }
        public DbSet<DefinicionAtributo> DefinicionAtributo { get; set; }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<StockMovement> MovimientosStock { get; set; }

        public DbSet<Transaccion> Transacciones { get; set; }
        public DbSet<LineaTransaccion> LineasTransaccion { get; set; }

        public DbSet<Pago> Pagos { get; set; }

        public DbSet<Moneda> Monedas { get; set; }
        public DbSet<TasaCambio> TasasCambio { get; set; }

        public DbSet<CashMovement> MovimientosCaja { get; set; }

        public DbSet<Consignment> Consignaciones { get; set; }

        public DbSet<ServiceDetail> ServiciosDetalle { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Permiso> Permisos { get; set; }

        public DbSet<UsuarioRol> UsuariosRoles { get; set; }
        public DbSet<RolPermiso> RolesPermisos { get; set; }

        // =========================
        // ⚙️ Fluent API
        // =========================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // 📌 CATEGORIA (SELF)
            // =========================
            modelBuilder.Entity<Categoria>()
                .HasOne(c => c.Padre)
                .WithMany(c => c.Hijos)
                .HasForeignKey(c => c.PadreId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // 📌 CATEGORIA - ATRIBUTOS
            // =========================
            modelBuilder.Entity<CategoriaAtributo>()
                .HasOne(ca => ca.Categoria)
                .WithMany(c => c.AtributosConfigurados)
                .HasForeignKey(ca => ca.CategoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CategoriaAtributo>()
                .HasOne(ca => ca.DefinicionAtributo)
                .WithMany(a => a.Categorias)
                .HasForeignKey(ca => ca.DefinicionAtributoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CategoriaAtributo>()
                .HasIndex(ca => new { ca.CategoriaId, ca.DefinicionAtributoId })
                .IsUnique();

            // =========================
            // 📌 ITEM
            // =========================
            modelBuilder.Entity<Item>()
                .HasOne(i => i.Categoria)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // =========================
            // 📌 ITEM - ATRIBUTOS
            // =========================
            modelBuilder.Entity<ValorAtributoItem>()
                .HasOne(v => v.Item)
                .WithMany(i => i.Atributos)
                .HasForeignKey(v => v.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ValorAtributoItem>()
                .HasOne(v => v.DefinicionAtributo)
                .WithMany(d => d.Valores)
                .HasForeignKey(v => v.DefinicionAtributoId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // 📌 ITEM - TAGS (N:N)
            // =========================
            modelBuilder.Entity<ItemTag>()
                .HasKey(it => new { it.ItemId, it.TagId });

            modelBuilder.Entity<ItemTag>()
                .HasOne(it => it.Item)
                .WithMany(i => i.ItemTags)
                .HasForeignKey(it => it.ItemId);

            modelBuilder.Entity<ItemTag>()
                .HasOne(it => it.Tag)
                .WithMany(t => t.ItemTags)
                .HasForeignKey(it => it.TagId);

            modelBuilder.Entity<Tag>()
                .HasIndex(t => t.Nombre)
                .IsUnique();

            // =========================
            // 📌 STOCK
            // =========================
            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Item)
                .WithMany()
                .HasForeignKey(s => s.ItemId);

            modelBuilder.Entity<StockMovement>()
                .HasOne(m => m.Item)
                .WithMany()
                .HasForeignKey(m => m.ItemId);

            // =========================
            // 📌 TRANSACCION
            // =========================
            modelBuilder.Entity<Transaccion>()
                .HasOne(t => t.Persona)
                .WithMany(p => p.Transacciones)
                .HasForeignKey(t => t.PersonaId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Transaccion>()
                .HasOne(t => t.Moneda)
                .WithMany()
                .HasForeignKey(t => t.MonedaId);

            // =========================
            // 📌 LINEAS
            // =========================
            modelBuilder.Entity<LineaTransaccion>()
                .HasOne(l => l.Transaccion)
                .WithMany(t => t.LineasTransaccion)
                .HasForeignKey(l => l.TransaccionId);

            modelBuilder.Entity<LineaTransaccion>()
                .HasOne(l => l.Item)
                .WithMany()
                .HasForeignKey(l => l.ItemId)
                .OnDelete(DeleteBehavior.SetNull);

            // =========================
            // 📌 PAGOS
            // =========================
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Transaction)
                .WithMany(t => t.Pagos)
                .HasForeignKey(p => p.TransaccionId);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Moneda)
                .WithMany()
                .HasForeignKey(p => p.MonedaId);

            // =========================
            // 📌 CONSIGNACION
            // =========================
            modelBuilder.Entity<Consignment>()
                .HasOne(c => c.Owner)
                .WithMany()
                .HasForeignKey(c => c.OwnerId);

            modelBuilder.Entity<Consignment>()
                .HasOne(c => c.Item)
                .WithMany()
                .HasForeignKey(c => c.ItemId);

            // =========================
            // 📌 SERVICE DETAIL
            // =========================
            modelBuilder.Entity<ServiceDetail>()
                .HasOne(s => s.Transaccion)
                .WithMany()
                .HasForeignKey(s => s.TransaccionId);

            // =========================
            // 📌 MONEDA
            // =========================
            modelBuilder.Entity<Moneda>()
                .HasIndex(m => m.Codigo)
                .IsUnique();

            // =========================
            // 📌 TASA CAMBIO PRECISIÓN
            // =========================
            modelBuilder.Entity<TasaCambio>()
                .Property(t => t.Rate)
                .HasPrecision(18, 6);

            // =========================
            // 📌 CAJA
            // =========================
            modelBuilder.Entity<CashMovement>()
                .Property(c => c.Amount)
                .HasPrecision(18, 2);

            // =========================
            // 📌 PRECISION DECIMAL GLOBAL
            // =========================
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var properties = entity.GetProperties()
                    .Where(p => p.ClrType == typeof(decimal));

                foreach (var property in properties)
                {
                    property.SetPrecision(18);
                    property.SetScale(2);
                }
            }

            // =========================
            // 🔐 USUARIO - ROL (N:N)
            // =========================
            modelBuilder.Entity<UsuarioRol>()
                .HasKey(ur => new { ur.UserId, ur.RolId });

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Usuario)
                .WithMany(u => u.UsuarioRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Rol)
                .WithMany()
                .HasForeignKey(ur => ur.RolId);

            // =========================
            // 🔐 ROL - PERMISO (N:N)
            // =========================
            modelBuilder.Entity<RolPermiso>()
                .HasKey(rp => new { rp.RolId, rp.PermisoId });

            modelBuilder.Entity<RolPermiso>()
                .HasOne(rp => rp.Rol)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RolId);

            modelBuilder.Entity<RolPermiso>()
                .HasOne(rp => rp.Permiso)
                .WithMany()
                .HasForeignKey(rp => rp.PermisoId);

            // =========================
            // 🔐 ÍNDICES IMPORTANTES
            // =========================
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Permiso>()
                .HasIndex(p => p.Code)
                .IsUnique();
        }
    }
}