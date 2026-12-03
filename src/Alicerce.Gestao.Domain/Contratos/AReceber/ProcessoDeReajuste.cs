namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>
/// Reajuste: a unidade é o PROCESSO (protocolo), que junta vários BMs (revisão do especialista, 29/09/2026).
/// </summary>
/// <param name="Primeira">A primeira medição do processo na ordem do servidor: dá nome, unidade e situação.</param>
/// <param name="Linhas">Em ordem de competência.</param>
public sealed record ProcessoDeReajuste(string Chave, MedicaoAReceber Primeira, IReadOnlyList<LinhaAReceber> Linhas, UltimaMudanca? Mudou)
{
    public string Obra => Primeira.Obra;

    public string Contrato => Primeira.Contrato;

    public string? Protocolo => string.IsNullOrEmpty(Primeira.Protocolo) ? null : Primeira.Protocolo;

    public bool SemProtocolo => Protocolo is null;

    public string? Situacao => Primeira.Situacao;

    public string? Unidade => Primeira.Unidade;

    public decimal Valor => Linhas.Sum(l => l.Valor);

    public EtapaDaEsteira Etapa => Linhas.Max(l => l.Etapa);

    public bool NaEmpresa => Etapa <= EtapaDaEsteira.FaltaProtocolar;

    public int Nivel => Linhas.Max(l => l.Nivel);

    public int Dias => Linhas.Max(l => l.Dias);

    public bool SemData => Linhas.All(l => l.SemData);

    public DateOnly? Tramitou => Linhas.Max(l => l.Dados.Tramitou);

    /// <summary>Os números dos BMs em ordem; sem número conta como zero.</summary>
    public IReadOnlyList<int> Bms => [.. Linhas.Select(l => l.Dados.Bm ?? 0).Order()];
}
