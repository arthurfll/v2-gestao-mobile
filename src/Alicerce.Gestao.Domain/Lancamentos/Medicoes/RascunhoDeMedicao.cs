using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>O formulário de medição como está digitado (frontend/src/paginas/Medicoes.tsx, <c>FormMedicao</c>).</summary>
public sealed record RascunhoDeMedicao
{
    public int? ObraId { get; init; }

    public string Bm { get; init; } = string.Empty;

    public TipoDeMedicao Tipo { get; init; }

    /// <summary>Primeiro dia do mês.</summary>
    public DateOnly? Competencia { get; init; }

    public string Valor { get; init; } = string.Empty;

    public int IdStatus { get; init; } = 1;

    public string StatusProcesso { get; init; } = string.Empty;

    public string Protocolo { get; init; } = string.Empty;

    public string SituacaoProtocolo { get; init; } = string.Empty;

    public string EmpenhoPago { get; init; } = string.Empty;

    public string EmpenhoPendente { get; init; } = string.Empty;

    public string Nf { get; init; } = string.Empty;

    public string Observacao { get; init; } = string.Empty;

    /// <summary>Nulo = o padrão da obra.</summary>
    public RegimeDeRetencao? Regime { get; init; }

    public string Pct { get; init; } = string.Empty;

    public string RetencaoInformada { get; init; } = string.Empty;

    public string Entrega { get; init; } = string.Empty;

    public bool NotaPaga { get; init; }

    public bool Terceirizado { get; init; }

    public bool EmpenhadoPendente { get; init; }

    /// <summary>Texto digitado por tipo de serviço.</summary>
    public IReadOnlyDictionary<int, string> Servicos { get; init; } = new Dictionary<int, string>();

    /// <summary>Medição cadastrada a partir de uma nota do ERP: só as obras do contrato dela.</summary>
    public int? ContratoDaNota { get; init; }

    public decimal? ValorLido => LeitorDeNumero.Ler(Valor);

    public decimal SomaDosServicos => Servicos.Values.Sum(t => LeitorDeNumero.Ler(t) ?? 0);

    /// <summary>A soma dos serviços bate com o valor da nota.</summary>
    public bool ServicosConferem => Math.Abs(SomaDosServicos - (ValorLido ?? 0)) < 0.01m;

    /// <summary>Há o bastante para pedir a prévia do cálculo.</summary>
    public bool PodeCalcular => ObraId is > 0 && ValorLido is not null && Competencia is not null;

    public static RascunhoDeMedicao De(DetalheDaMedicao detalhe)
    {
        var d = detalhe.Dados;
        return new()
        {
            ObraId = d.ObraId,
            Bm = d.Bm?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
            Tipo = d.Tipo,
            Competencia = d.Competencia,
            Valor = Formato.Numero(d.Valor),
            IdStatus = d.IdStatus,
            StatusProcesso = d.StatusProcesso ?? string.Empty,
            Protocolo = d.Protocolo ?? string.Empty,
            SituacaoProtocolo = d.SituacaoProtocolo ?? string.Empty,
            EmpenhoPago = Numero(d.EmpenhoPago),
            EmpenhoPendente = Numero(d.EmpenhoPendente),
            Nf = d.Nf ?? string.Empty,
            Observacao = d.Observacao ?? string.Empty,
            Regime = d.Regime,
            Pct = Numero(d.Pct),
            RetencaoInformada = Numero(d.RetencaoInformada),
            Entrega = d.EntregaPrefeitura is { } e ? Formato.Data(e) : string.Empty,
            NotaPaga = d.NotaPaga,
            Terceirizado = d.Terceirizado,
            EmpenhadoPendente = d.EmpenhadoPendente,
            Servicos = (d.Composicao ?? []).ToDictionary(p => p.Tipo, p => Formato.Numero(p.Valor)),
        };
    }

    /// <summary>"Cadastrar medição" numa nota do ERP sem medição no site.</summary>
    public static RascunhoDeMedicao DaNota(NotaSemMedicao n) => new()
    {
        ObraId = n.ObraId is > 0 ? n.ObraId : null,
        Bm = n.Bm is > 0 ? n.Bm.Value.ToString(CultureInfo.InvariantCulture) : string.Empty,
        Tipo = n.Tipo,
        Competencia = n.Competencia is { } c ? new DateOnly(c.Year, c.Month, 1) : null,
        Valor = Formato.Numero(n.Valor),
        Nf = n.Numero,
        Regime = RegimeDeRetencao.Informado,
        RetencaoInformada = Formato.Numero(n.Retencao),
        ContratoDaNota = n.ContratoId,
        Observacao = $"Cadastrada pela NF {n.Numero} do Informakon"
            + (string.IsNullOrEmpty(n.Empenho) ? string.Empty : $" (empenho {n.Empenho})"),
    };

    public RegimeDeRetencao RegimeEfetivo(ObraCadastrada? obra) => Regime ?? obra?.Regime ?? RegimeDeRetencao.Informado;

    /// <summary>Trocar a obra volta ao padrão dela, menos quando a medição vem de uma nota.</summary>
    public RascunhoDeMedicao ComObra(int? obra) => ContratoDaNota is null
        ? this with { ObraId = obra, Regime = null, Pct = string.Empty }
        : this with { ObraId = obra };

    public DadosDaMedicao ParaDados(ObraCadastrada? obra)
    {
        var regime = RegimeEfetivo(obra);
        CamposDigitados.Inteiro(Bm, out var bm);
        CamposDigitados.Data(Entrega, out var entrega);
        return new(
            ObraId ?? 0, bm, Tipo, Competencia, ValorLido ?? 0, IdStatus, OuNulo(StatusProcesso), OuNulo(Protocolo),
            OuNulo(SituacaoProtocolo), Opcional(EmpenhoPago), Opcional(EmpenhoPendente), OuNulo(Nf), OuNulo(Observacao),
            NotaPaga, Terceirizado, EmpenhadoPendente, regime,
            regime == RegimeDeRetencao.PercentualFixo ? Opcional(Pct) : null,
            regime == RegimeDeRetencao.PorServico
                ? [.. Servicos.OrderBy(s => s.Key).Select(s => new ParcelaDeServico(s.Key, LeitorDeNumero.Ler(s.Value) ?? 0))]
                : null,
            regime == RegimeDeRetencao.Informado ? Opcional(RetencaoInformada) : null,
            entrega);
    }

    /// <summary>O primeiro campo que não dá para ler; nulo quando está tudo legível.</summary>
    public string? CampoIlegivel(ObraCadastrada? obra)
    {
        var regime = RegimeEfetivo(obra);
        return !CamposDigitados.Inteiro(Bm, out _) ? "Nº do BM"
            : ValorLido is null ? "Valor da nota / BM"
            : LeitorDeNumero.Ler(EmpenhoPago) is null ? "Empenho pago"
            : LeitorDeNumero.Ler(EmpenhoPendente) is null ? "Empenho pendente"
            : !CamposDigitados.Data(Entrega, out _) ? "Entregue à prefeitura em"
            : regime == RegimeDeRetencao.PercentualFixo && LeitorDeNumero.Ler(Pct) is null ? "Percentual"
            : regime == RegimeDeRetencao.Informado && LeitorDeNumero.Ler(RetencaoInformada) is null ? "Valor retido"
            : regime == RegimeDeRetencao.PorServico && Servicos.Values.Any(t => LeitorDeNumero.Ler(t) is null) ? "Valor medido do serviço"
            : null;
    }

    private static string Numero(decimal? valor) => valor is { } v ? Formato.Numero(v) : string.Empty;

    private static string? OuNulo(string texto) => texto.Length == 0 ? null : texto;

    private static decimal? Opcional(string texto) => texto.Length == 0 ? null : LeitorDeNumero.Ler(texto);
}
