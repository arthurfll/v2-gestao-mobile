using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <summary>
/// Porte dos cálculos de <c>montarCarteira</c> (frontend/src/paginas/contratos/carteira.ts), mockup v2 aprovado
/// em 23/09/2026. A situação vale para cartões, mapa e lista; o a receber, os reajustes e as protocoladas olham
/// todas as medições, como na origem.
/// </summary>
public sealed class AnaliseDaCarteira
{
    public const string SemLeituraDoSigsop = "Sem leitura do SIGSOP";
    public const string NaPrefeitura = "Prefeitura";

    public AnaliseDaCarteira(ModeloDeContratos modelo, SituacaoDaCarteira situacao)
    {
        Modelo = modelo;
        Situacao = situacao;
        Visiveis = [.. modelo.Contratos.Where(k => NaSituacao(k, situacao) && (k.Total != 0 || k.Medido != 0))];
        ComValor = [.. Visiveis.Where(k => !k.SemValor)];
        SemValor = [.. Visiveis.Where(k => k.SemValor)];
        Concluidos = [.. modelo.Contratos.Where(k => k.Concluido)];
        Pendentes = [.. modelo.Medicoes.Where(m => m.Pendente > 0)];
        SemProtocolo = [.. Pendentes.Where(m => !m.Reajuste && !m.NoOrgao)];
        Ordenados = [.. Visiveis.OrderByDescending(k => k.Alerta is not null).ThenByDescending(k => k.Saldo ?? 0)];
    }

    public ModeloDeContratos Modelo { get; }

    public SituacaoDaCarteira Situacao { get; }

    public IReadOnlyList<ContratoAnalisado> Visiveis { get; }

    /// <summary>Os visíveis com alerta primeiro; depois, pelo maior saldo a medir.</summary>
    public IReadOnlyList<ContratoAnalisado> Ordenados { get; }

    public IReadOnlyList<ContratoAnalisado> ComValor { get; }

    public IReadOnlyList<ContratoAnalisado> SemValor { get; }

    public IReadOnlyList<ContratoAnalisado> Concluidos { get; }

    /// <summary>Os concluídos aparecem à parte só quando se olham os ativos.</summary>
    public IReadOnlyList<ContratoAnalisado> ConcluidosNaLista => Situacao == SituacaoDaCarteira.Ativos ? Concluidos : [];

    public IReadOnlyList<MedicaoAnalisada> Pendentes { get; }

    public IReadOnlyList<MedicaoAnalisada> SemProtocolo { get; }

    public decimal Total => ComValor.Sum(k => k.Total);

    public decimal MedidoComValor => ComValor.Sum(k => k.Medido);

    public decimal Medido => Visiveis.Sum(k => k.Medido);

    public decimal Recebido => Visiveis.Sum(k => k.Recebido);

    public decimal AReceberDosVisiveis => Visiveis.Sum(k => k.AReceber);

    public decimal Retencao => Visiveis.Sum(k => k.Retencao);

    public decimal AReceber => Modelo.Medicoes.Sum(m => m.Pendente);

    public decimal Saldo => ComValor.Sum(k => k.Saldo ?? 0);

    public IReadOnlyList<ContratoAnalisado> AIniciar => [.. ComValor.Where(k => k.AIniciar)];

    public int ComAlerta => Visiveis.Count(k => k.Alerta is not null);

    /// <summary>Largura de referência das barras da carteira: o maior entre contrato e medido.</summary>
    public decimal Escala => Ordenados.Select(k => Math.Max(k.Total, k.Medido)).Append(1).Max();

    public ContratoAnalisado? MaiorSaldo => Ordenados.FirstOrDefault(k => k.Alerta is null && k.Saldo is not (null or 0));

    public IReadOnlyList<GrupoDeReajuste> Reajustes() =>
        [.. Pendentes.Where(m => m.Reajuste)
            .GroupBy(m => string.IsNullOrEmpty(m.Dados.Protocolo) ? "sem protocolo · " + m.Obra.Id : m.Dados.Protocolo)
            .Select(g => new GrupoDeReajuste(g.Key, [.. g], Modelo.Contrato(g.First().Obra.Contrato)))
            .OrderByDescending(g => g.ReajusteMaiorQueOContrato)
            .ThenByDescending(g => g.Pendente)];

    public IReadOnlyList<MedicaoAnalisada> Protocoladas() => [.. Pendentes.Where(m => !m.Reajuste && m.NoOrgao)];

    public IReadOnlyList<GrupoNoOrgao> PorUnidade() =>
        [.. Protocoladas()
            .GroupBy(m => m.Obra.Orgao == ObraDoContrato.Prefeitura
                ? NaPrefeitura
                : TextosDeContratos.Unidade(m.Dados.Unidade) ?? SemLeituraDoSigsop)
            .Select(g => new GrupoNoOrgao(g.Key, [.. g]))
            .OrderByDescending(g => g.Pendente)];

    /// <summary>Municípios com obra entre os contratos visíveis, já normalizados.</summary>
    public IReadOnlySet<string> MunicipiosComObra() =>
        Visiveis.SelectMany(k => k.Cidades).Select(NomeDeMunicipio.Normalizar).ToHashSet(StringComparer.Ordinal);

    /// <summary>Do maior saldo para o menor: as bolhas grandes são desenhadas primeiro.</summary>
    public IReadOnlyList<ContratoNoMapa> NoMapa() =>
        [.. Visiveis.OrderByDescending(k => k.Saldo ?? 0)
            .Select(k => new ContratoNoMapa(k, k.Medicoes.Where(m => m.Pendente > 0).Select(m => m.Nivel).Append(0).Max()))];

    private static bool NaSituacao(ContratoAnalisado k, SituacaoDaCarteira situacao) => situacao switch
    {
        SituacaoDaCarteira.Ativos => k.Dados.Situacao == ContratoCadastrado.Ativa,
        SituacaoDaCarteira.Finalizados => k.Dados.Situacao == ContratoCadastrado.Finalizada,
        _ => true,
    };
}
