using CompraProgramada.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace CompraProgramada.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.ToTable("Clientes");
        b.HasKey(c => c.Id);
        b.Property(c => c.Id).ValueGeneratedOnAdd();
        b.Property(c => c.Nome).IsRequired().HasMaxLength(200);
        b.Property(c => c.CPF).IsRequired().HasMaxLength(11);
        b.HasIndex(c => c.CPF).IsUnique();
        b.Property(c => c.Email).IsRequired().HasMaxLength(200);
        b.Property(c => c.ValorMensal).HasColumnType("decimal(18,2)");
        b.Property(c => c.Ativo).HasDefaultValue(true);
    }
}

public class ContaGraficaConfiguration : IEntityTypeConfiguration<ContaGrafica>
{
    public void Configure(EntityTypeBuilder<ContaGrafica> b)
    {
        b.ToTable("ContasGraficas");
        b.HasKey(c => c.Id);
        b.Property(c => c.NumeroConta).IsRequired().HasMaxLength(20);
        b.HasIndex(c => c.NumeroConta).IsUnique();
        b.Property(c => c.Tipo).HasConversion<string>().IsRequired();
    }
}

public class CustodiaConfiguration : IEntityTypeConfiguration<Custodia>
{
    public void Configure(EntityTypeBuilder<Custodia> b)
    {
        b.ToTable("Custodias");
        b.HasKey(c => c.Id);
        b.Property(c => c.Ticker).IsRequired().HasMaxLength(10);
        b.Property(c => c.Quantidade).IsRequired();
        b.Property(c => c.PrecoMedio).HasColumnType("decimal(18,4)");
        b.HasIndex(c => new { c.ContaGraficaId, c.Ticker }).IsUnique();
    }
}

public class CestaConfiguration : IEntityTypeConfiguration<CestaRecomendacao>
{
    public void Configure(EntityTypeBuilder<CestaRecomendacao> b)
    {
        b.ToTable("CestasRecomendacao");
        b.HasKey(c => c.Id);
        b.Property(c => c.Nome).IsRequired().HasMaxLength(100);
        b.HasMany(c => c.Itens).WithOne().HasForeignKey("CestaId").OnDelete(DeleteBehavior.Cascade);
    }
}

public class OrdemCompraConfiguration : IEntityTypeConfiguration<OrdemCompra>
{
    public void Configure(EntityTypeBuilder<OrdemCompra> b)
    {
        b.ToTable("OrdensCompra");
        b.HasKey(o => o.Id);
        b.Property(o => o.Ticker).IsRequired().HasMaxLength(10);
        b.Property(o => o.PrecoUnitario).HasColumnType("decimal(18,4)");
        b.Property(o => o.TipoMercado).HasConversion<string>();
    }
}

public class CotacaoConfiguration : IEntityTypeConfiguration<Cotacao>
{
    public void Configure(EntityTypeBuilder<Cotacao> b)
    {
        b.ToTable("Cotacoes");
        b.HasKey(c => c.Id);
        b.Property(c => c.Ticker).IsRequired().HasMaxLength(10);
        b.HasIndex(c => new { c.DataPregao, c.Ticker }).IsUnique();
        b.Property(c => c.PrecoFechamento).HasColumnType("decimal(18,4)");
        b.Property(c => c.PrecoAbertura).HasColumnType("decimal(18,4)");
        b.Property(c => c.PrecoMaximo).HasColumnType("decimal(18,4)");
        b.Property(c => c.PrecoMinimo).HasColumnType("decimal(18,4)");
    }
}