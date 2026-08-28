using System.Security.Cryptography;
using LotteryGenerator.Models;

namespace LotteryGenerator.Services;

public record ResultadoSorteio(
    string TipoId,
    string TipoNome,
    string CorTema,
    List<int> Numeros,
    List<int>? NumerosSegundoSorteio,
    string? MesDaSorte
);

/// <summary>
/// Generates random number combinations for Brazilian lottery-style games.
/// This is a pick generator only — it has no connection to Caixa Econômica
/// Federal and does not place real bets.
/// </summary>
public class LotteryService
{
    private static readonly string[] Meses =
    {
        "Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho",
        "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro"
    };

    public ResultadoSorteio? Gerar(string tipoId)
    {
        if (!LotteryCatalog.Jogos.TryGetValue(tipoId, out var jogo))
        {
            return null;
        }

        var numeros = SortearNumeros(jogo.Minimo, jogo.Maximo, jogo.QuantidadeNumeros);
        List<int>? segundoSorteio = jogo.SorteioDuplo
            ? SortearNumeros(jogo.Minimo, jogo.Maximo, jogo.QuantidadeNumeros)
            : null;
        string? mes = jogo.TemMesDaSorte ? Meses[RandomInt(0, Meses.Length - 1)] : null;

        return new ResultadoSorteio(
            jogo.Id,
            jogo.Nome,
            jogo.CorTema,
            numeros,
            segundoSorteio,
            mes
        );
    }

    /// <summary>Fisher-Yates sample using a cryptographically secure RNG.</summary>
    private static List<int> SortearNumeros(int min, int max, int quantidade)
    {
        var pool = Enumerable.Range(min, max - min + 1).ToList();

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = RandomInt(0, i);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        return pool.Take(quantidade).OrderBy(n => n).ToList();
    }

    private static int RandomInt(int minInclusive, int maxInclusive)
    {
        return RandomNumberGenerator.GetInt32(minInclusive, maxInclusive + 1);
    }
}
