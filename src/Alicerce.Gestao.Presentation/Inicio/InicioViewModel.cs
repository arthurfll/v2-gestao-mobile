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
public sealed partial class InicioViewModel : ObservableObject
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

    [ObservableProperty]
    public partial IReadOnlyList<Porta> Portas { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    public partial string? Erro { get; set; }

    public bool TemErro => Erro is not null;

    public bool DadosFicticios => _aviso.Texto is not null;

    [RelayCommand]
    private async Task CarregarAsync(CancellationToken cancelamento)
    {
        Erro = null;
        var resultado = await _leitor.ObterAsync(cancelamento);
        if (resultado.Sucesso)
        {
            Portas = Montar(resultado.Valor);
        }
        else
        {
            Erro = resultado.Falha!.Mensagem;
            Portas = [.. Montar(null).Select(p => p with { Valor = "—", Aviso = "números indisponíveis" })];
        }
    }

    private List<Porta> Montar(PainelInicial? dados)
    {
        var portas = new List<Porta>();
        string Numero() => $"{portas.Count + 1:00} · ACESSAR";

        if (_usuario.Pode(Telas.Tesouraria))
        {
            portas.Add(Financeiro(Numero(), dados?.Financeiro));
        }

        var telaDeContratos = new[] { (Telas.Carteira, "carteira"), (Telas.AReceber, "acompanhamento"), (Telas.PorObra, "porobra") }
            .FirstOrDefault(t => _usuario.Pode(t.Item1)).Item2;
        if (telaDeContratos is not null)
        {
            portas.Add(Contratos(Numero(), telaDeContratos, dados?.Contratos));
        }

        if (_usuario.Pode(Telas.Compras))
        {
            portas.Add(Compras(Numero(), dados));
        }

        return portas;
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
            Valor = Moeda.Compacto(r.PosicaoBancaria, 1),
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

        return dados is null
            ? porta
            : porta with
            {
                Valor = Moeda.Compacto(dados.Compras.GastoNoAno, 1),
                Aviso = dados.Compras.Situacao,
                AvisoDeAtencao = dados.Compras.Indisponivel,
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
