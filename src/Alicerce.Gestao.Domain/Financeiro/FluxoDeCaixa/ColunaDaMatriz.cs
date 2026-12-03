namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <param name="Rotulo">Cabeçalho da coluna.</param>
/// <param name="Descricao">Como a coluna é citada nos detalhes e no título dos lançamentos.</param>
public sealed record ColunaDaMatriz(TipoDeColuna Tipo, DateOnly De, DateOnly Ate, string Rotulo, string Descricao)
{
    /// <summary>"Mês" é o primeiro dia dele.</summary>
    public DateOnly Mes => new(De.Year, De.Month, 1);
}
