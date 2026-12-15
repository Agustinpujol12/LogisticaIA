using LogisticaIA.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogisticaIA.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Origen).IsRequired().HasMaxLength(250);
            entity.Property(p => p.Destino).IsRequired().HasMaxLength(250);
            entity.Property(p => p.TextoOriginal).IsRequired();
            entity.Property(p => p.MontoCobro).HasPrecision(18, 2);
        });
    }
}