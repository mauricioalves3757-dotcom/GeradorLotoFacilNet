using LotteryGenerator.Models;
using LotteryGenerator.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<LotteryService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin());
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors();

app.MapGet("/api/jogos", () =>
{
    var jogos = LotteryCatalog.Jogos.Values
        .Select(j => new
        {
            j.Id,
            j.Nome,
            j.Minimo,
            j.Maximo,
            j.QuantidadeNumeros,
            j.CorTema,
            j.SorteioDuplo,
            j.TemMesDaSorte
        });
    return Results.Ok(jogos);
});

app.MapGet("/api/gerar", (string tipo, LotteryService service) =>
{
    var resultado = service.Gerar(tipo);
    return resultado is null
        ? Results.NotFound(new { erro = $"Jogo '{tipo}' não encontrado." })
        : Results.Ok(resultado);
});

app.Run();
