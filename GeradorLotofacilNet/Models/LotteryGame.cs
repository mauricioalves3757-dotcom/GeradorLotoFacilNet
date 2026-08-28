namespace LotteryGenerator.Models;

/// <summary>
/// Describes the drawing rules for one lottery game (Loteria Caixa style).
/// </summary>
public class LotteryGame
{
    public string Id { get; init; } = string.Empty;
    public string Nome { get; init; } = string.Empty;
    public int Minimo { get; init; }
    public int Maximo { get; init; }
    public int QuantidadeNumeros { get; init; }
    public string CorTema { get; init; } = "#1B1B1B";

    /// <summary>Dupla Sena draws two independent sets in the same game.</summary>
    public bool SorteioDuplo { get; init; } = false;

    /// <summary>Dia de Sorte also draws a lucky month.</summary>
    public bool TemMesDaSorte { get; init; } = false;
}

public static class LotteryCatalog
{
    public static readonly Dictionary<string, LotteryGame> Jogos = new()
    {
        ["lotofacil"] = new LotteryGame
        {
            Id = "lotofacil",
            Nome = "Lotofácil",
            Minimo = 1,
            Maximo = 25,
            QuantidadeNumeros = 15,
            CorTema = "#7E2A8C"
        },
    };
}
