namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>
/// Resposta de <c>GET /api/resultado</c> (DadosResultado, frontend/src/paginas/resultado/desenho.ts).
/// </summary>
/// <param name="Restrito">Escopo LISTA: sem escritório e sem a visão da empresa.</param>
/// <param name="LiquidosRecebidos">
/// Nulo aqui ou em <paramref name="Conciliacao"/> é resposta incompleta, diferente de lista vazia: a Financeira fica
/// "a conferir".
/// </param>
public sealed record DadosDoResultado(
    DateOnly Hoje,
    bool Restrito,
    IReadOnlyList<ContratoNoResultado> Contratos,
    IReadOnlyList<CentroDoResultado> Centros,
    IReadOnlyList<MedicaoNoResultado> Medicoes,
    IReadOnlyList<LancamentoEconomico> Economico,
    IReadOnlyList<LancamentoPago> Pagos,
    IReadOnlyList<RecebidoNoMes> Recebidos,
    IReadOnlyList<APagarNoCentro> APagar,
    IReadOnlyList<CompraDeFornecedor> Fornecedores,
    IReadOnlyList<string> CentrosExcluidos,
    IReadOnlyList<EventoDeRecebimento> Eventos,
    IReadOnlyList<LiquidoRecebido>? LiquidosRecebidos,
    IReadOnlyList<ConciliacaoDoCentro>? Conciliacao,
    IReadOnlyList<EstoqueNoResultado> Estoque)
{
    /// <summary>
    /// Obras ocultas por padrão (Administração › Filtros e regras, 08/10/2026): saem de tudo nesta tela, com os
    /// centros e os números desses centros (<c>filtrarOcultos</c>).
    /// </summary>
    public DadosDoResultado SemOcultos()
    {
        var ocultos = Contratos.Where(k => !k.ApareceNoPadrao).Select(k => k.Id).ToHashSet();
        if (ocultos.Count == 0)
        {
            return this;
        }

        var centros = Centros.Where(c => c.Contrato is not { } k || !ocultos.Contains(k)).ToList();
        var sks = centros.Select(c => c.Sk).ToHashSet();
        return this with
        {
            Contratos = [.. Contratos.Where(k => !ocultos.Contains(k.Id))],
            Centros = centros,
            Medicoes = [.. Medicoes.Where(m => !ocultos.Contains(m.Contrato))],
            Economico = [.. Economico.Where(r => sks.Contains(r.Sk))],
            Pagos = [.. Pagos.Where(r => sks.Contains(r.Sk))],
            Recebidos = [.. Recebidos.Where(r => sks.Contains(r.Sk))],
            Fornecedores = [.. Fornecedores.Where(r => sks.Contains(r.Sk))],
            APagar = [.. APagar.Where(r => sks.Contains(r.Sk))],
            Eventos = [.. Eventos.Where(e => sks.Contains(e.Sk))],
            LiquidosRecebidos = LiquidosRecebidos?.Where(a => sks.Contains(a.Sk)).ToList(),
            Conciliacao = Conciliacao?.Where(c => sks.Contains(c.Sk)).ToList(),
            Estoque = [.. Estoque.Where(e => !ocultos.Contains(e.Contrato))],
        };
    }
}
