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

app.MapPost("/api/produtos", async (CriarProdutoDto dto, AppDbContext context) =>
{
    var produto = new Produto { Nome = dto.Nome, Valor = dto.Valor };

    context.Produtos.Add(produto);

    await context.SaveChangesAsync();

    return Results.Created($"/api/produtos/{produto.Id}", produto);


});

app.Run();