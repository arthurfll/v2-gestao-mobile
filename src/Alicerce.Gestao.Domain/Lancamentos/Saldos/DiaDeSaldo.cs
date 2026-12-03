namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

public sealed record DiaDeSaldo(
    DateOnly Data,
    bool Lancado,
    string? SalvoPor,
    DateTimeOffset? SalvoEm,
    DateOnly? DataAnterior,
    IReadOnlyList<ContaDoDia> Contas,
    IReadOnlyList<AjusteDoDia> Ajustes,
    IReadOnlyList<DateOnly> DiasLancados,
    bool PodeEditar);
