namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Uma linha da matriz de detalhamento, aberta sob demanda.</summary>
public sealed class NoDaMatriz
{
    public required string Id { get; init; }

    public required string Rotulo { get; init; }

    public required int Nivel { get; init; }

    public required TipoDeNo Tipo { get; init; }

    public IReadOnlyList<Saida> Saidas { get; init; } = [];

    public IReadOnlyList<Entrada> Entradas { get; init; } = [];

    /// <summary>A linha é um beneficiário: dá para abrir a ficha dele.</summary>
    public string? Beneficiario { get; init; }

    /// <summary>Linha calculada: não tem lançamentos próprios.</summary>
    public Func<DateOnly, DateOnly, decimal>? Calculo { get; init; }

    public Func<IReadOnlyList<NoDaMatriz>>? Filhos { get; init; }

    public bool Calculada => Calculo is not null;

    public decimal Valor(DateOnly de, DateOnly ate)
    {
        if (Calculo is not null)
        {
            return Calculo(de, ate);
        }

        var entradas = Entradas.Where(e => e.Data >= de && e.Data <= ate).Sum(e => e.Valor);
        var saidas = Saidas.Where(s => s.Data >= de && s.Data <= ate).Sum(s => s.Valor);
        return Tipo switch { TipoDeNo.Entradas => entradas, TipoDeNo.Saidas => saidas, _ => entradas - saidas };
    }

    public decimal Valor(ColunaDaMatriz coluna) => Valor(coluna.De, coluna.Ate);

    public decimal Valor(Intervalo intervalo) => Valor(intervalo.De, intervalo.Ate);
}
