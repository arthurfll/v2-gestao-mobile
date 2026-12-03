namespace Alicerce.Gestao.Domain.Lancamentos.Estoques;

public sealed record MesDeEstoque(
    DateOnly Mes, IReadOnlyList<ObraNoEstoque> Obras, bool Lancado, string? SalvoPor, DateTimeOffset? SalvoEm,
    IReadOnlyList<DateOnly> MesesLancados, bool PodeEditar);
