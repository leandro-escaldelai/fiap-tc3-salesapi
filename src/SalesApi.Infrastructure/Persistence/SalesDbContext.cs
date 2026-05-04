using Microsoft.EntityFrameworkCore;
using SalesApi.Domain.Entities;

namespace SalesApi.Infrastructure.Persistence;

public sealed class SalesDbContext : DbContext
{
    public DbSet<Sale> Sales => Set<Sale>();

    public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sale>(b =>
        {
            b.ToTable("venda");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasColumnName("id");
            b.Property(x => x.IdComprador).HasColumnName("id_comprador").IsRequired();
            b.Property(x => x.IdVeiculo).HasColumnName("id_veiculo").IsRequired();
            b.Property(x => x.IdProprietario).HasColumnName("id_proprietario").IsRequired();
            b.Property(x => x.Data)
                .HasColumnName("data")
                .HasConversion(
                    v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
                .IsRequired();
            b.Property(x => x.Proposta).HasColumnName("proposta").HasColumnType("numeric(18,2)").IsRequired();
            b.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(50)
                .HasConversion<string>()
                .IsRequired();
            b.HasIndex(x => x.IdVeiculo).HasDatabaseName("ix_venda_veiculo");
            b.HasIndex(x => x.IdComprador).HasDatabaseName("ix_venda_comprador");
        });
    }
}
