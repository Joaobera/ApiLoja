using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao aplicar as migrações no banco de dados.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/produtos", async (AppDbContext db) =>
{

    var lista = await db.Produtos
    .AsNoTracking()
    .ToListAsync();

    return Results.Ok(lista);

});

app.MapPost("/api/produtos", async (ProdutoDto dto, AppDbContext context) =>
{
    var produto = new Produto { Nome = dto.Nome, Valor = dto.Valor };

    context.Produtos.Add(produto);

    await context.SaveChangesAsync();

    return Results.Created($"/api/produtos/{produto.Id}", produto);


});

app.MapPut("/api/produtos/{id}", async (int id, ProdutoDto dto, AppDbContext context) =>
{
    var produtoExistente = await context.Produtos.FirstOrDefaultAsync(p => p.Id == id);

    if (produtoExistente is null)
    {
        return Results.NotFound();
    }

    produtoExistente.Nome = dto.Nome;
    produtoExistente.Valor = dto.Valor;

    await context.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/api/produtos/{id}", async (int id, AppDbContext context) =>
{
    var produto = await context.Produtos.FirstOrDefaultAsync(p => p.Id == id);

    if (produto is null)
    {
        return Results.NotFound();
    }

    context.Produtos.Remove(produto);

    await context.SaveChangesAsync();

    return Results.NoContent();

});

app.MapPatch("/api/produtos/{id}", async (int id, PatchProdutoDto dto, AppDbContext context) =>
{

    var produtoExistente = await context.Produtos.FirstOrDefaultAsync(p => p.Id == id);

    if (produtoExistente is null)
    {
        return Results.NotFound();
    }

    if (dto.Nome is not null)
    {
        produtoExistente.Nome = dto.Nome;
    }

    if (dto.Valor.HasValue)
    {
        produtoExistente.Valor = dto.Valor.Value;
    }

    await context.SaveChangesAsync();

    return Results.NoContent();


});


app.Run();