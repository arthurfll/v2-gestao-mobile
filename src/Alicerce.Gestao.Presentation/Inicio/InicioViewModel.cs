using System.Globalization;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Inicio;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Inicio;

/// <summary>As portas da página inicial: só aparecem as que o perfil pode abrir.</summary>
public sealed partial class InicioViewModel : TelaViewModel
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private readonly ILeitorDoPainelInicial _leitor;
    private readonly Usuario _usuario;
    private readonly AvisoDeAmbiente _aviso;
    private readonly Action<string> _abrir;

    public InicioViewModel(ILeitorDoPainelInicial leitor, Usuario usuario, AvisoDeAmbiente aviso, Action<string> abrir)
    {
        (_leitor, _usuario, _aviso, _abrir) = (leitor, usuario, aviso, abrir);
        Portas = Montar(null);
    }

    private PainelInicial? _dados;

    [ObservableProperty]
    public partial IReadOnlyList<Porta> Portas { get; set; }

    public bool DadosFicticios => _aviso.Texto is not null;

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resultado = await _leitor.ObterAsync(cancelamento);
        if (!Aceitar(resultado))
        {
            if (_dados is null)
            {
                Portas = [.. Montar(null).Select(p => p with { Valor = "—", Aviso = "números indisponíveis" })];
            }

            return;
        }

        var novo = resultado.Valor;
        // Falha ao atualizar não apaga o número que já estava na porta.
        _dados = novo with
        {
            Financeiro = Manter(novo.Financeiro, _dados?.Financeiro),
            Contratos = Manter(novo.Contratos, _dados?.Contratos),
            Compras = Manter(novo.Compras, _dados?.Compras),
        };
        TemDados = true;
        Portas = Montar(_dados);

        string?[] falhas =
        [
            Falhou("a Tesouraria", novo.Financeiro?.Erro),
            Falhou("os Contratos", novo.Contratos?.Erro),
            Falhou("o Início", novo.Compras?.Erro),
        ];
        Erro = falhas.Any(f => f is not null) ? string.Join('\n', falhas.OfType<string>()) : null;
    }

    private static ParteDoPainel<T>? Manter<T>(ParteDoPainel<T>? nova, ParteDoPainel<T>? antiga)
        where T : class => nova is { Dados: null } && antiga?.Dados is { } dados ? nova with { Dados = dados } : nova;

    private static string? Falhou(string oQue, string? erro) =>
        erro is null ? null : $"Não foi possível carregar {oQue}: {erro}";

    private List<Porta> Montar(PainelInicial? dados)
    {
        var portas = new List<Porta>();
        string Numero() => $"{portas.Count + 1:00} · ACESSAR";

        if (_usuario.Pode(Telas.Tesouraria))
        {
            portas.Add(Financeiro(Numero(), dados?.Financeiro?.Dados));
        }

        var telaDeContratos = new[] { (Telas.Carteira, "carteira"), (Telas.AReceber, "acompanhamento"), (Telas.PorObra, "porobra") }
            .FirstOrDefault(t => _usuario.Pode(t.Item1)).Item2;
        if (telaDeContratos is not null)
        {
            portas.Add(Contratos(Numero(), telaDeContratos, dados?.Contratos?.Dados));
        }

        if (_usuario.Pode(Telas.Compras))
        {
            portas.Add(Compras(Numero(), dados));
        }

        // Sem número, a porta diz por quê em vez de ficar "carregando…".
        return dados is null
            ? portas
            : [.. portas.Select(p => p.Aviso == "carregando…"
                ? p with { Valor = "—", Aviso = "números indisponíveis" }
                : p)];
    }

    private Porta Financeiro(string numero, ResumoFinanceiro? r)
    {
        var porta = new Porta(
            numero, "Financeiro", "Fluxo de caixa, tesouraria, contas a pagar e impostos.", "POSIÇÃO BANCÁRIA HOJE",
            Abrir("tesouraria"))
        {
            Atalhos = [new("Tesouraria", Abrir("tesouraria")), new("Contas a pagar", Abrir("contaspagar"))],
        };

        if (r is null)
        {
            return porta;
        }

        var meses = r.Meses.Select(m => new BarraDoMes(Mes(m.Mes), m.Liquido, m.Parcial)).ToList();
        return porta with
        {
            Valor = r.PosicaoBancaria is { } posicao ? Moeda.Compacto(posicao, 1) : "—",
            Aviso = r.Situacao,
            AvisoDeAtencao = r.FaltaDeCaixa,
            Meses = meses,
            DescricaoDoGrafico = "Resultado de caixa por mês: "
                + string.Join("; ", meses.Select(m => $"{m.Rotulo} {Moeda.Compacto(m.Liquido)}")),
        };
    }

    private Porta Contratos(string numero, string rota, ResumoContratos? r)
    {
        (string Titulo, string Tela, string Rota)[] atalhos =
        [
            ("Carteira", Telas.Carteira, "carteira"),
            ("Medições a receber", Telas.AReceber, "acompanhamento"),
            ("Por obra", Telas.PorObra, "porobra"),
        ];
        var porta = new Porta(
            numero, "Contratos", "Carteira, medições, protocolos e reajustes.", "A RECEBER (LÍQUIDO)", Abrir(rota))
        {
            Foto = "porta1.jpg",
            Atalhos = [.. atalhos.Where(a => _usuario.Pode(a.Tela)).Select(a => new Atalho(a.Titulo, Abrir(a.Rota)))],
        };

        if (r is null)
        {
            return porta;
        }

        var maior = Math.Max(r.Etapas.Select(e => e.Valor).DefaultIfEmpty().Max(), 1m);
        return porta with
        {
            Valor = Moeda.Compacto(r.AReceber, 1),
            Aviso = r.Alerta,
            AvisoDeAtencao = true,
            Etapas = [.. r.Etapas.Select(e => new BarraDeEtapa(
                Nome(e.Etapa), Moeda.Compacto(e.Valor, 1).Replace("R$ ", string.Empty), (double)(e.Valor / maior), e.Etapa))],
        };
    }

    private Porta Compras(string numero, PainelInicial? dados)
    {
        var porta = new Porta(
            numero, "Compras", "Insumos, pedidos, atrasos e fichas por insumo/obra.",
            dados is null ? "GASTO DE INSUMOS" : $"GASTO DE INSUMOS {dados.Hoje.Year}", Abrir("compras"))
        {
            Foto = "porta2.jpg",
            Atalhos = [new("Visão geral", Abrir("compras"))],
        };

        return dados?.Compras?.Dados is not { } compras
            ? porta
            : porta with
            {
                Valor = compras.GastoNoAno is { } gasto ? Moeda.Compacto(gasto, 1) : "—",
                Aviso = compras.Situacao,
                AvisoDeAtencao = compras.Indisponivel,
            };
    }

    private RelayCommand Abrir(string rota) => new(() => _abrir(rota));

    private static string Mes(DateOnly mes) => mes.ToString("MMM", Cultura).TrimEnd('.');

    private static string Nome(EtapaAReceber etapa) => etapa switch
    {
        EtapaAReceber.SemProtocolo => "sem protocolo",
        EtapaAReceber.NoOrgao => "no órgão",
        _ => "reajustes",
    };
}
