namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Uma coluna do gráfico principal.</summary>
/// <param name="Camadas">Um valor por série selecionada, na ordem delas.</param>
/// <param name="AnoAnterior">Mesmo mês do ano anterior, quando comparável.</param>
public sealed record MesDaFolha(
    DateOnly Mes, bool Parcial, IReadOnlyList<decimal> Camadas, decimal Total, decimal? AnoAnterior,
    decimal? SobreMedido, bool AvisaSemSalario, bool AvisaPlr);
