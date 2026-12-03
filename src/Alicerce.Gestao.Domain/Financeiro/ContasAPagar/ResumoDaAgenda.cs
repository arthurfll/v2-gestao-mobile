namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <param name="Resumo">Textos e valor das linhas que passaram nos filtros.</param>
/// <param name="ValorTotal">Valor da obrigação inteira.</param>
/// <param name="Parcial">Os filtros recortaram parte do rateio.</param>
/// <param name="Linhas">Linhas originais que sobraram.</param>
public sealed record ResumoDaAgenda<T>(
    ResumoDeTitulos Resumo, decimal ValorTotal, bool Parcial, int QuantidadeTotal, IReadOnlyList<T> Linhas)
    where T : ILinhaDeTitulo;
