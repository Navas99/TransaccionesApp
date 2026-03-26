using Microsoft.EntityFrameworkCore;
using transactionsPayApp.Models;

namespace transactionsPayApp.Data
{
    public class TransaccionesDbContext : DbContext
    {
        public TransaccionesDbContext(DbContextOptions<TransaccionesDbContext> options)
            : base(options) { }

        
        public DbSet<Transaccion> Transacciones { get; set; }
        public DbSet<EventoTransaccion> EventosTransaccion { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------------
            // Transaccion → EventoTransaccion (1:N)
            // -----------------------------
            modelBuilder.Entity<Transaccion>()
                .HasMany(t => t.Eventos)
                .WithOne(e => e.Transaccion)
                .HasForeignKey(e => e.TransaccionId)
                .OnDelete(DeleteBehavior.Cascade);

            // -----------------------------
            // Transaccion → Notificacion (1:1)
            // -----------------------------
            modelBuilder.Entity<Transaccion>()
                .HasOne(t => t.Notificacion)
                .WithOne(n => n.Transaccion)
                .HasForeignKey<Notificacion>(n => n.TransaccionId);

        }
    }
}
