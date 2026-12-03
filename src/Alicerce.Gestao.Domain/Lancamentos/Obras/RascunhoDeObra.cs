using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Domain.Lancamentos.Obras;

/// <summary>O formulário de obra como está digitado (frontend/src/paginas/Medicoes.tsx, <c>Obras</c>).</summary>
/// <param name="Original">Nulo na obra nova.</param>
/// <param name="Centros">Marcados, na ordem em que foram marcados: o primeiro é o principal.</param>
public sealed record RascunhoDeObra(
    ObraCadastrada? Original, int? ContratoId, string Nome, string Codigo, OrgaoDaObra Orgao, bool Automacao,
    RegimeDeRetencao Regime, string Pct, string AliqIss, string AliqInss, string AliqIr, bool Ativa,
    IReadOnlyList<CentroDeCusto> Centros)
{
    public static RascunhoDeObra Nova() => new(
        null, null, string.Empty, string.Empty, OrgaoDaObra.Outro, false, RegimeDeRetencao.PercentualFixo, string.Empty,
        Formato.Numero(ObraCadastrada.IssPadrao), Formato.Numero(ObraCadastrada.InssPadrao),
        Formato.Numero(ObraCadastrada.IrPadrao), true, []);

    public static RascunhoDeObra De(ObraCadastrada o) => new(
        o, o.ContratoId, o.Nome, o.Codigo ?? string.Empty, o.Orgao, o.Automacao, o.Regime,
        o.Pct is { } p ? Formato.Numero(p) : string.Empty, Formato.Numero(o.AliqIss), Formato.Numero(o.AliqInss),
        Formato.Numero(o.AliqIr), o.Ativa, o.Centros);

    /// <summary>Número ilegível num campo que a regra escolhida mostra.</summary>
    public bool TemNumeroInvalido => Regime switch
    {
        RegimeDeRetencao.PercentualFixo => Ilegivel(Pct),
        RegimeDeRetencao.PorServico => Ilegivel(AliqIss) || Ilegivel(AliqInss) || Ilegivel(AliqIr),
        _ => false,
    };

    public bool PodeSalvar => ContratoId is > 0 && Nome.Length > 0 && !TemNumeroInvalido;

    /// <summary>Centros oferecidos: os do contrato escolhido ou ainda livres; os já marcados continuam à vista.</summary>
    public IReadOnlyList<CentroDeCusto> OpcoesDeCentro(IReadOnlyList<CentroDeCusto> todos)
    {
        var disponiveis = todos.Where(c => c.ContratoId is null or 0 || c.ContratoId == ContratoId).ToList();
        return
        [
            .. Centros.Where(c => disponiveis.All(x => x.Sk != c.Sk)).Select(c => c with { ContratoId = ContratoId, Contrato = null }),
            .. disponiveis,
        ];
    }

    /// <summary>Tirar um centro que a obra já tinha é só do Super Admin.</summary>
    public bool CentroTravado(int sk, bool superadmin) => !superadmin && (Original?.Centros.Any(c => c.Sk == sk) ?? false);

    /// <summary>Desativar a obra é só do Super Admin.</summary>
    public bool PodeInativar(bool superadmin) => superadmin || Original is not { Ativa: true };

    public RascunhoDeObra Alternar(CentroDeCusto centro) => this with
    {
        Centros = Centros.Any(c => c.Sk == centro.Sk) ? [.. Centros.Where(c => c.Sk != centro.Sk)] : [.. Centros, centro],
    };

    public DadosDaObra ParaDados(bool superadmin) => new(
        ContratoId ?? 0, Nome, Codigo.Length == 0 ? null : Codigo, Orgao, Automacao, Regime,
        Lido(Pct, Original?.Pct),
        Lido(AliqIss, Original?.AliqIss ?? ObraCadastrada.IssPadrao) ?? ObraCadastrada.IssPadrao,
        Lido(AliqInss, Original?.AliqInss ?? ObraCadastrada.InssPadrao) ?? ObraCadastrada.InssPadrao,
        Lido(AliqIr, Original?.AliqIr ?? ObraCadastrada.IrPadrao) ?? ObraCadastrada.IrPadrao,
        Ativa,
        Vinculos.ParaEnviar(Original?.Centros.Select(c => c.Sk) ?? [], Centros.Select(c => c.Sk), superadmin));

    private static bool Ilegivel(string texto) => LeitorDeNumero.Ler(texto) is null;

    // Campo não mexido segue com o valor guardado, sem passar pelo texto de duas casas; mexido, vale o que se lê.
    private static decimal? Lido(string texto, decimal? guardado) =>
        texto == (guardado is { } g ? Formato.Numero(g) : string.Empty) ? guardado : LeitorDeNumero.Ler(texto);
}
