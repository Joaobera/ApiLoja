using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Produto> Produtos => Set<Produto>();


}

public class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public decimal Valor { get; set; }
}

public record PatchProdutoDto(string? Nome, decimal? Valor);
public record ProdutoDto(string Nome, decimal Valor);


