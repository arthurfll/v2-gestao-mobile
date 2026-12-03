using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.Presentation.Contratos.Painel;

/// <summary>Cartão de indicador com a barra e a legenda que a web desenha dentro dele.</summary>
public sealed class IndicadorDeContratos(
    string rotulo, string valor, string contexto, Tom tom = Tom.Normal, Detalhe? detalhe = null,
    IReadOnlyList<Segmento>? barra = null, IReadOnlyList<Legenda>? legendas = null)
{
    public string Rotulo => rotulo;

    public string Valor => valor;

    public string Contexto => contexto;

    public Tom Tom => tom;

    public Detalhe? Detalhe => detalhe;

    public IReadOnlyList<Segmento> Barra { get; } = barra ?? [];

    public IReadOnlyList<Legenda> Legendas { get; } = legendas ?? [];

    public bool TemBarra => Barra.Any(s => s.Valor > 0);

    public bool TemLegendas => Legendas.Count > 0;

    // Quando há legenda, o contexto é ela: não se repete o texto.
    public IndicadorViewModel Cartao { get; } =
        new(rotulo, valor, legendas is { Count: > 0 } ? string.Empty : contexto, tom, detalhe);
}
