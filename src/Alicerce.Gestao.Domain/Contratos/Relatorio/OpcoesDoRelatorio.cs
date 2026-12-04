namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <summary>O universo do escopo do usuário, sem os filtros do recorte.</summary>
public sealed record OpcoesDoRelatorio(
    IReadOnlyList<ContratoDoFiltro> Contratos,
    IReadOnlyList<ObraDoFiltro> Obras,
    IReadOnlyList<DateOnly> Competencias)
{
    public static OpcoesDoRelatorio Vazias { get; } = new([], [], []);

    public IReadOnlyList<ObraDoFiltro> ObrasDo(int? contrato) =>
        contrato is null ? Obras : [.. Obras.Where(o => o.Contrato == contrato)];
}
