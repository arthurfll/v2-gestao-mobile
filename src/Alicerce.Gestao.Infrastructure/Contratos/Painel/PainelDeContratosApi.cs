using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

public sealed class PainelDeContratosApi(ClienteApi api) : ILeitorDoPainelDeContratos
{
    public Task<Resultado<DadosDeContratos>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/painel/contratos", JsonDoPainelDeContratos.Default.PainelDeContratosDto, Mapear, cancelamento);

    internal static DadosDeContratos Mapear(PainelDeContratosDto d) => new(
        DataDaApi.Dia(d.Hoje),
        [.. d.Contratos.Select(k => new ContratoCadastrado(k.Id, k.Nome, k.Situacao, k.Valor, k.Aditivo))],
        [.. d.Cidades.Select(c => new CidadeDoContrato(c.Id, c.Cidade))],
        [.. d.Obras.Select(o => new ObraDoContrato(o.Id, o.Contrato, o.Nome, o.Codigo, o.Orgao, o.Ativa))],
        [.. d.Medicoes.Select(m => new MedicaoLancada(
            m.Id, m.Obra, Tipo(m.Tipo), m.Bm, DataDaApi.Dia(m.Comp), m.Bruto, m.Ret, m.Status, m.Prot, m.Processo,
            m.Protocolo, m.Unidade, m.Situacao, DataDaApi.DiaOpcional(m.Tramitou), DataDaApi.DiaOpcional(m.Entrega),
            m.Paga, m.RecErp, m.Pendente))],
        [.. d.Recebimentos.Select(r => new RecebimentoDaMedicao(r.Id, DataDaApi.Dia(r.Data), r.Valor, r.Fonte, r.Base))],
        [.. d.Centros.Select(c => new CentroLigado(c.Contrato, c.Sk, c.Nome, c.Origem, c.G90, c.Informakon))],
        [.. d.ObraCentro.Select(c => new CentroLigado(c.Obra, c.Sk, c.Nome, c.Origem, c.G90, c.Informakon))]);

    private static TipoDeMedicao Tipo(string tipo) => tipo switch
    {
        "MEDICAO" => TipoDeMedicao.Medicao,
        "REAJUSTE" => TipoDeMedicao.Reajuste,
        _ => throw new FormatException("Tipo de medição desconhecido."),
    };
}
