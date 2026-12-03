namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>Uma medição na esteira.</summary>
/// <param name="Nivel">0 em dia; 1 mais de 30 dias sem andamento no órgão; 2 mais de 60.</param>
/// <param name="Dias">-1 quando a SOP não informa a data.</param>
/// <param name="Inconsistencia">O que conferir no cadastro ou no ERP; nulo quando está coerente.</param>
public sealed record LinhaAReceber(
    MedicaoAReceber Dados, EtapaDaEsteira Etapa, int Nivel, int Dias, bool SemData, string Texto, string Curto, string? Inconsistencia)
{
    public bool NaEmpresa => Etapa <= EtapaDaEsteira.FaltaProtocolar;

    public decimal Valor => Dados.AReceber;
}
