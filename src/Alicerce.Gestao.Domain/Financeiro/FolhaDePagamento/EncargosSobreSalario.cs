namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <param name="MesesComInssBaixo">INSS abaixo da metade do normal recente: costuma ser guia paga com atraso.</param>
public sealed record EncargosSobreSalario(
    decimal Inss, decimal Fgts, IReadOnlyList<DateOnly> MesesComInssBaixo, decimal InssVencido, DateOnly? VencidoDesde,
    decimal InssPorFgtsAnterior, decimal InssPorFgtsAtual, bool Queda, IReadOnlyList<EncargosDoMes> UltimosMeses)
{
    public bool Alerta => MesesComInssBaixo.Count > 0 || VencidoDesde is not null;
}
