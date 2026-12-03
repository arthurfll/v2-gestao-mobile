using System.Globalization;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Financeiro › Tesouraria (docs/telas/tesouraria.md).</summary>
public sealed partial class TesourariaViewModel : TelaViewModel
{
    private const int Semanas = ProjecaoDeCaixa.Semanas;

    private readonly ILeitorDaTesouraria _leitor;
    private ProjecaoDeCaixa? _caixa;
    private SimulacaoDeCaixa _simulacao = SimulacaoDeCaixa.Padrao;
    private ProjecaoDasSemanas? _noErp;
    private ProjecaoDasSemanas? _cenario;
    private int _semana = -1;

    public TesourariaViewModel(ILeitorDaTesouraria leitor)
    {
        _leitor = leitor;
        Controles = new(() => _simulacao, Aplicar);
        Gaveta = new(
            () => _caixa is null ? null : new MemoriaDaTesouraria(_caixa, _simulacao, _noErp!, _cenario!),
            () => $"Cenário {_simulacao.Cenario?.Nome ?? "personalizado"}: {TextosDaTesouraria.Premissas(_simulacao)}");
    }

    public ControlesDaSimulacaoViewModel Controles { get; }

    public GavetaDaTesourariaViewModel Gaveta { get; }

    [ObservableProperty]
    public partial bool SemSaldo { get; set; }

    [ObservableProperty]
    public partial bool MostrandoPainel { get; set; }

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Simulando))]
    public partial string? Terminos { get; set; }

    public bool Simulando => Terminos is not null;

    [ObservableProperty]
    public partial string Carimbo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool SaldoVelho { get; set; }

    [ObservableProperty]
    public partial string LeituraDoErp { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemFiltroDeCentros))]
    public partial string? FiltroDeCentros { get; set; }

    public bool TemFiltroDeCentros => FiltroDeCentros is not null;

    [ObservableProperty]
    public partial Detalhe? CentrosFora { get; set; }

    [ObservableProperty]
    public partial bool MostrandoCentros { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Ficha> Cenarios { get; set; } = [];

    [ObservableProperty]
    public partial bool Modificado { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<CartaoDaTesouraria> Cartoes { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDaProjecao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial GraficoDaProjecao Grafico { get; set; } = GraficoDaProjecao.Vazio;

    [ObservableProperty]
    public partial IReadOnlyList<Detalhe> DetalhesDaSemana { get; set; } = [];

    [ObservableProperty]
    public partial bool SemanaProjetada { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RotuloDaTabela))]
    public partial bool MostrandoTabela { get; set; }

    public string RotuloDaTabela => MostrandoTabela ? "Ver gráfico" : "Ver tabela";

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDaTabelaDeSemanas> Tabela { get; set; } = [];

    [ObservableProperty]
    public partial Detalhe? AjudaDaProjecao { get; set; }

    [ObservableProperty]
    public partial Detalhe? AjudaDosBancos { get; set; }

    [ObservableProperty]
    public partial Detalhe? AjudaDaCascata { get; set; }

    [ObservableProperty]
    public partial bool MostrandoAjudaDaProjecao { get; set; }

    [ObservableProperty]
    public partial bool MostrandoAjudaDosBancos { get; set; }

    [ObservableProperty]
    public partial bool MostrandoAjudaDaCascata { get; set; }

    [ObservableProperty]
    public partial string TituloDosBancos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IntervaloDeBarra? UsoDoLimite { get; set; }

    [ObservableProperty]
    public partial string TextoDoLimite { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaComBarra> Bancos { get; set; } = [];

    [ObservableProperty]
    public partial string RodapeDosBancos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TituloDaCascata { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaComBarra> Cascata { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoMes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SubtituloDoMes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaComBarra> Meses { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoDestino { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemDestinos))]
    public partial IReadOnlyList<LinhaComBarra> Destinos { get; set; } = [];

    public bool SemDestinos => Destinos.Count == 0;

    /// <summary>Botão voltar do aparelho: fecha o que está por cima antes de sair da tela.</summary>
    public override bool Voltar()
    {
        if (!Gaveta.Aberta)
        {
            return false;
        }

        Gaveta.Aberta = false;
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await _leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        var dados = resposta.Valor;
        SemSaldo = dados.Contas.Count == 0;
        MostrandoPainel = !SemSaldo;
        if (SemSaldo)
        {
            _caixa = null;
            Gaveta.Aberta = false;
        }
        else
        {
            _caixa = new ProjecaoDeCaixa(dados);
            MontarFixos();
            Montar();
        }

        TemDados = true;
    }

    private static string Brl(decimal v) => Texto.Reais(v);

    private static string Comp(decimal v, int casas = 2) => Moeda.Compacto(v, casas);

    private static string Dm(DateOnly d) => TextosDaTesouraria.DiaEMes(d);

    private void Aplicar(SimulacaoDeCaixa simulacao)
    {
        _simulacao = simulacao;
        Montar();
    }

    [RelayCommand]
    private void Restaurar() => Aplicar(SimulacaoDeCaixa.Padrao);

    [RelayCommand]
    private void AlternarCentros() => MostrandoCentros = !MostrandoCentros;

    [RelayCommand]
    private void AlternarAjudaDaProjecao() => MostrandoAjudaDaProjecao = !MostrandoAjudaDaProjecao;

    [RelayCommand]
    private void AlternarAjudaDosBancos() => MostrandoAjudaDosBancos = !MostrandoAjudaDosBancos;

    [RelayCommand]
    private void AlternarAjudaDaCascata() => MostrandoAjudaDaCascata = !MostrandoAjudaDaCascata;

    [RelayCommand]
    private void AlternarTabela() => MostrandoTabela = !MostrandoTabela;

    [RelayCommand]
    private void ComoLer() => Gaveta.AbrirPremissas(
    [
        ("Saldo de hoje", PremissaDaCascata()),
        ("Projeção", PremissaDaProjecao),
        ("Bancos", PremissaDosBancos()),
        ("Protocolada", "Status Aguardando Financeiro, Fechada, Aguardando Recebimento ou Protocolado; ou processo da SOP \"Aguardando Empenho\"; ou obra da SOP com número de protocolo. Obras de prefeitura: vale o status, com a data de entrega à prefeitura."),
        ("Cenários", "Otimista, Base (padrão) e Pessimista, definidos na auditoria de tesouraria de 25/09/2026: mudam o gasto médio, a medição por mês e quanto dos vencidos se paga a mais. Toque na cascata para ver a conta de cada número."),
        ("Simulação", "Adiar empurra só o que pode esperar (fora impostos, folha e dívida bancária). Antecipar recebíveis vale só para medições protocoladas: o banco adianta o dinheiro e cobra juros (estimados em taxa × ½ mês sobre o valor antecipado)."),
    ]);

    [RelayCommand]
    private void SelecionarSemana(int indice)
    {
        _semana = _semana == indice ? -1 : indice;
        MontarSemana();
    }

    [RelayCommand]
    private void VerContaDaSemana()
    {
        var semana = _semana - Grafico.Realizadas;
        if (semana >= 0)
        {
            Gaveta.Abrir(AbaDaMemoria.Semana, semana);
        }
    }

    private const string PremissaDaProjecao =
        "Linha cheia: só com o que está no ERP (a receber pelas regras de 30/60 dias, contas lançadas pelo vencimento e os atrasados que o cenário manda pagar). Linha tracejada: o cenário, que soma o gasto normal ainda não lançado (média sem empréstimos) e as próximas medições pela curva real de recebimento. A pior semana marcada é a do cenário.";

    private string PremissaDosBancos() =>
        $"Limite livre = limite total − utilizado. Dinheiro que entra em conta com limite tomado é usado pelo banco para abater o limite. Aplicações bloqueadas ({Comp(_caixa!.AplicadoBloqueado)}) não entram no saldo.";

    private string PremissaDaCascata() =>
        $"Hoje = saldo em conta + aplicado livre, das {_caixa!.Dados.Contas.Count} contas do último Saldo Bancário lançado. Cheio = está no ERP; tracejado = estimativa. Toque numa barra para ver a conta.";

    // O que não muda com a simulação.
    private void MontarFixos()
    {
        var dados = _caixa!.Dados;
        var saldoDe = dados.Contas[0].Data;
        SaldoVelho = ProjecaoDeCaixa.DiasEntre(saldoDe, dados.Hoje) > 2;
        Carimbo = $"Posição {Dm(dados.Hoje)} · saldo lançado {Dm(saldoDe)}";
        var lido = dados.ErpAtualizado is { } instante
            ? FusoDaEmpresa.Converter(instante).ToString("dd'/'MM'/'yyyy', 'HH':'mm", CultureInfo.InvariantCulture)
            : "—";
        LeituraDoErp = $"ERP lido em {lido} (o mais antigo entre G90 e Informakon)";
        var fora = dados.CentrosExcluidos;
        FiltroDeCentros = fora.Count == 0 ? null : $"Filtro: {fora.Count} centro{(fora.Count > 1 ? "s" : string.Empty)} fora";
        CentrosFora = fora.Count == 0 ? null : new("Filtro do Administrador", [],
            "Estes centros não entram nos números.\n· " + string.Join("\n· ", fora)
            + "\n\nLançamentos internos (entre empresas do grupo, crédito/débito de impostos) também ficam fora.");
        AjudaDaProjecao = new("Premissa", [], PremissaDaProjecao);
        AjudaDosBancos = new("Premissa", [], PremissaDosBancos());
        AjudaDaCascata = new("Premissa", [], PremissaDaCascata());
        MontarBancos();
        MontarMeses();
        MontarDestinos();
    }

    private void Montar()
    {
        if (_caixa is null)
        {
            return;
        }

        _noErp = _caixa.Projetar(_simulacao, false);
        _cenario = _caixa.Projetar(_simulacao, true);
        var semSimular = _caixa.Projetar(_simulacao.SemSimular(), true);

        Manchete = TextosDaTesouraria.Manchete(_caixa, _simulacao, _cenario);
        Terminos = TextosDaTesouraria.Terminos(_simulacao);
        var emUso = _simulacao.Cenario;
        Cenarios = [.. CenarioDeCaixa.Todos.Select(c => new Ficha(
            c.Nome, c == emUso, new RelayCommand(() => Aplicar(_simulacao with { Premissas = c.Premissas }))))];
        Modificado = _simulacao.Mexeu || emUso != CenarioDeCaixa.Base;
        MontarCartoes(semSimular);
        MontarProjecao();
        MontarCascata();
        Controles.Montar(_caixa);
        Gaveta.Atualizar();
    }

    private void MontarCartoes(ProjecaoDasSemanas semSimular)
    {
        var abertos = Cartoes.Select(c => c.Aberto).ToList();
        var cartoes = new[] { PiorMomento(semSimular), PosicaoBancaria(), AReceber(), Vencidos(), Estoque() };
        for (var i = 0; i < Math.Min(abertos.Count, cartoes.Length); i++)
        {
            cartoes[i].Aberto = abertos[i];
        }

        Cartoes = cartoes;
    }

    private CartaoDaTesouraria PiorMomento(ProjecaoDasSemanas semSimular)
    {
        var caixa = _caixa!;
        var falta = TextosDaTesouraria.Falta(caixa, _cenario!);
        var rotulo = falta != 0 ? "▼ Falta de caixa no pior momento" : "✓ Folga de caixa no pior momento";
        return new()
        {
            Rotulo = rotulo,
            Valor = falta != 0 ? Comp(falta) : Comp(_cenario!.Menor + caixa.LimiteLivre),
            Contexto = TextosDaTesouraria.ContextoDoPiorMomento(caixa, _simulacao, _noErp!, _cenario!, semSimular),
            Falta = falta != 0,
            Folga = falta == 0,
            Detalhes = [new(rotulo, [], TextosDaTesouraria.ExplicacaoDoPiorMomento(caixa))],
            RotuloDaAcao = "Ver a conta da pior semana",
            Acao = new RelayCommand(() => Gaveta.Abrir(AbaDaMemoria.Semana)),
        };
    }

    private CartaoDaTesouraria PosicaoBancaria()
    {
        var caixa = _caixa!;
        return new()
        {
            Rotulo = "Posição bancária hoje",
            Valor = Comp(caixa.PosicaoLiquida),
            Contexto = $"em conta {Comp(caixa.CaixaDeHoje)} − limite usado {Comp(caixa.LimiteUsado)}",
            Barra = [new(caixa.LimiteUsado, "TesNeutro"), new(caixa.LimiteLivre, "TesLivre")],
            Detalhes =
            [
                new("Posição bancária hoje",
                [
                    new("Limite usado", Brl(caixa.LimiteUsado), "TesNeutro"),
                    new($"Limite livre · liquidez imediata {Comp(caixa.CaixaDeHoje + caixa.LimiteLivre)}", Brl(caixa.LimiteLivre), "TesLivre"),
                ]),
            ],
        };
    }

    private CartaoDaTesouraria AReceber()
    {
        var caixa = _caixa!;
        (string Curto, string Cor, string Titulo, Func<ItemAReceber, bool> Filtro)[] faixas =
        [
            ("30d", "TesSeq600", "Protocoladas · até 30 dias", r => r.Tipo == ItemAReceber.Medicao && r.Protocolada),
            ("60d", "TesSeq400", "Não protocoladas · até 60 dias", r => r.Tipo == ItemAReceber.Medicao && !r.Protocolada),
            ("reaj.", "TesSeq250", "Reajustes · incerto", r => r.Tipo == ItemAReceber.Reajuste),
        ];
        const int maximo = 9;
        var porFaixa = faixas.Select(f => (f.Curto, f.Cor, f.Titulo,
            Itens: caixa.Dados.Receber.Where(f.Filtro).OrderByDescending(r => r.Valor).ToList())).ToList();
        var total = caixa.Protocoladas + caixa.NaoProtocoladas + caixa.Reajustes;
        return new()
        {
            Rotulo = "A receber (líquido de retenção)",
            Valor = Comp(total),
            Contexto = string.Empty,
            Barra = [.. porFaixa.Select(f => new Segmento(f.Itens.Sum(r => r.Valor), f.Cor))],
            Legendas = [.. porFaixa.Select(f => new Legenda(
                $"{Comp(f.Itens.Sum(r => r.Valor)).Replace("R$ ", string.Empty, StringComparison.Ordinal)} {f.Curto}", f.Cor))],
            Detalhes = [.. porFaixa.Select(f =>
            {
                var linhas = f.Itens.Take(maximo).Select(r => new LinhaDeDetalhe(
                    r.Obra + (r.Bm is { } bm and not 0 ? $" · BM {bm}" : string.Empty), Brl(r.Valor), f.Cor)).ToList();
                if (f.Itens.Count > maximo)
                {
                    linhas.Add(new($"+ {f.Itens.Count - maximo} outras", Brl(f.Itens.Skip(maximo).Sum(r => r.Valor))));
                }

                return new Detalhe($"{f.Titulo} · {Brl(f.Itens.Sum(r => r.Valor))}", linhas);
            })],
            RotuloDaAcao = "Ver todas as medições",
            Acao = new RelayCommand(() => Gaveta.Abrir(AbaDaMemoria.AReceber)),
        };
    }

    private CartaoDaTesouraria Vencidos()
    {
        var caixa = _caixa!;
        var informakon = caixa.TotalVencido - caixa.VencidoNoG90;
        return new()
        {
            Rotulo = "Vencidos e não pagos",
            Valor = Comp(caixa.TotalVencido),
            Contexto = $"{Comp(informakon)} Informakon · {Comp(caixa.VencidoNoG90)} G90",
            Barra = [new(informakon, "TesCritico"), new(caixa.VencidoNoG90, "TesG90")],
            Detalhes =
            [
                new("Vencidos e não pagos",
                [
                    new("Informakon (ERP novo)", Brl(informakon), "TesCritico"),
                    new("G90 (ERP antigo)", Brl(caixa.VencidoNoG90), "TesG90"),
                ]),
            ],
            RotuloDaAcao = "Ver os atrasados",
            Acao = new RelayCommand(() => Gaveta.Abrir(AbaDaMemoria.Atrasados)),
        };
    }

    // estoque das obras (08/10/2026): no lugar de "Saídas futuras já no ERP" (que foi para a explicação do primeiro cartão)
    private CartaoDaTesouraria Estoque()
    {
        const int naLista = 12, naBarra = 5;
        var obras = _caixa!.Dados.Estoque.OrderByDescending(e => e.Valor).ToList();
        if (obras.Count == 0)
        {
            return new() { Rotulo = "Estoque nas obras", Valor = "—", Contexto = "ainda não lançado (Lançamentos › Estoque das obras)" };
        }

        var total = obras.Sum(e => e.Valor);
        var mes = obras.Max(e => e.Mes);
        var velhas = obras.Count(e => e.Mes < mes);
        var linhas = obras.Take(naLista).Select(e => new LinhaDeDetalhe(
            TextosDaTesouraria.NomeCurtoNoEstoque(e.Obra) + (e.Mes < mes ? $" ({Texto.Mes(e.Mes)})" : string.Empty),
            Brl(e.Valor), "TesSeq600")).ToList();
        if (obras.Count > naLista)
        {
            linhas.Add(new($"+ {obras.Count - naLista} obras", Brl(obras.Skip(naLista).Sum(e => e.Valor))));
        }

        return new()
        {
            Rotulo = "Estoque nas obras",
            Valor = Comp(total),
            Contexto = $"{obras.Count} obras · {Texto.Mes(mes)}"
                + (velhas > 0 ? $" · {velhas} desatualizada{(velhas > 1 ? "s" : string.Empty)}" : string.Empty),
            // as 5 maiores obras (uma cor só, do maior para o menor) + o resto em cinza
            Barra = [.. obras.Take(naBarra).Select(e => new Segmento(e.Valor, "TesSeq600")),
                new Segmento(obras.Skip(naBarra).Sum(e => e.Valor), "TesRestoDoEstoque")],
            Detalhes =
            [
                new($"Estoque nas obras · {Brl(total)}", linhas, velhas > 0
                    ? $"Entre parênteses: obra sem lançamento em {Texto.Mes(mes)} (vale o último valor)."
                    : $"Posição de {Texto.Mes(mes)} · lançado em Lançamentos › Estoque das obras."),
            ],
        };
    }

    private void MontarProjecao()
    {
        var caixa = _caixa!;
        var (p, t) = (_noErp!, _cenario!);
        var realizadas = caixa.Dados.RealizadoSemanas.Select(r => new SemanaNoGrafico(Dm(r.Inicio), r.Entradas, r.Saidas, true));
        var projetadas = Enumerable.Range(0, Semanas).Select(i => new SemanaNoGrafico(
            Dm(caixa.Janela[i].De), p.Entradas[i], p.Saidas[i], false, p.Saldo[i], t.Saldo[i]));
        var falta = -(t.Menor + caixa.LimiteLivre);
        var textoDoMenor = falta > 0 ? $"pior semana: falta {Comp(falta, 1)}" : $"menor saldo {Comp(t.Menor, 1)}";
        TituloDaProjecao = TextosDaTesouraria.TituloDaProjecao(caixa, _simulacao, t);
        Grafico = new(
            [.. realizadas, .. projetadas], caixa.LimiteLivre, t.SemanaDoMenor, textoDoMenor,
            Comp(p.Saldo[Semanas - 1], 1), Comp(t.Saldo[Semanas - 1], 1) + " estimado",
            $"Semanas realizadas e saldo projetado. {TituloDaProjecao}");
        Tabela = [.. Enumerable.Range(0, Semanas).Select(i => new LinhaDaTabelaDeSemanas(
            Dm(caixa.Janela[i].De), Brl(p.Entradas[i]), Brl(p.Saidas[i]), Brl(p.Saldo[i]), Brl(t.Saldo[i])))];
        MontarSemana();
    }

    private void MontarSemana()
    {
        if (_semana >= Grafico.Semanas.Count)
        {
            _semana = -1;
        }

        Grafico = Grafico with { Selecionada = _semana };
        var realizadas = Grafico.Realizadas;
        SemanaProjetada = _semana >= realizadas;
        if (_semana < 0)
        {
            DetalhesDaSemana = [];
            return;
        }

        DetalhesDaSemana = _semana < realizadas ? SemanaPassada(_caixa!.Dados.RealizadoSemanas[_semana]) : SemanaFutura(_semana - realizadas);
    }

    private static List<Detalhe> SemanaPassada(SemanaRealizada semana) =>
    [
        new($"Semana {Dm(semana.Inicio)} a {Dm(semana.Inicio.AddDays(6))} · REALIZADO",
        [
            new("Entrou", Brl(semana.Entradas), "TesEntradas"),
            new("Saiu", Brl(semana.Saidas), "TesSaidas"),
            new("Resultado da semana", Brl(semana.Entradas - semana.Saidas)),
        ], "O que de fato entrou e saiu nas contas, pelo ERP."),
    ];

    // em ordem de conta (pedido de 08/10/2026): caixa do início → entradas → saídas → saldo do fim
    private List<Detalhe> SemanaFutura(int i)
    {
        var caixa = _caixa!;
        var (p, t) = (_noErp!, _cenario!);
        var conta = new List<LinhaDeDetalhe>
        {
            new("Caixa no início da semana", Brl(i > 0 ? t.Saldo[i - 1] : caixa.CaixaDeHoje)),
            new("+ A receber (medições cadastradas)", Brl(p.Entradas[i]), "TesEntradas"),
        };
        if (t.MedicaoEstimada[i] != 0)
        {
            conta.Add(new("+ Novas medições (estimativa)", Brl(t.MedicaoEstimada[i]), "TesEntradas"));
        }

        conta.Add(new("− Contas lançadas no ERP", Brl(-(p.Saidas[i] - p.Atrasados[i])), "TesSaidas"));
        if (p.Atrasados[i] != 0)
        {
            conta.Add(new("− Atrasados regularizados", Brl(-p.Atrasados[i]), "TesSaidas"));
        }

        if (t.GastoEstimado[i] != 0)
        {
            conta.Add(new("− Gastos ainda não lançados (estimativa)", Brl(-t.GastoEstimado[i]), "TesSaidas"));
        }

        conta.Add(new("= Saldo no cenário", Brl(t.Saldo[i]), "TesTendencia"));

        // a linha cheia é OUTRA conta (sem estimativas), com o próprio caixa inicial — separada para não parecer continuação (08/10/2026)
        return
        [
            new($"Semana {Dm(caixa.Janela[i].De)} a {Dm(caixa.Janela[i].Ate)} · PROJEÇÃO", conta),
            new("Linha cheia · só o que está no ERP (sem estimativas)",
            [
                new("Caixa no início da semana", Brl(i > 0 ? p.Saldo[i - 1] : caixa.CaixaDeHoje)),
                new("+ A receber − contas lançadas" + (p.Atrasados[i] != 0 ? " − atrasados" : string.Empty), Brl(p.Entradas[i] - p.Saidas[i])),
                new("= Saldo só com o ERP", Brl(p.Saldo[i]), "TesSaldo"),
            ]),
        ];
    }

    private void MontarBancos()
    {
        var caixa = _caixa!;
        var uso = caixa.LimiteTotal != 0 ? caixa.LimiteUsado / caixa.LimiteTotal : 0;
        TituloDosBancos = $"{Texto.Porcento(uso)} do limite já está tomado — sobram {Comp(caixa.LimiteLivre)}";
        UsoDoLimite = new(0, Math.Clamp(uso, 0, 1), uso >= 0.9m ? "TesCritico" : "TesNeutro", Marca: 0.9m);
        TextoDoLimite = $"{Comp(caixa.LimiteUsado)} de {Comp(caixa.LimiteTotal)}";
        var abertos = Bancos.Where(b => b.Aberta).Select(b => b.Nome).ToHashSet(StringComparer.Ordinal);
        Bancos = [.. caixa.Dados.Contas.Where(c => c.LimiteTotal > 0)
            .OrderByDescending(c => c.LimiteUtilizado / c.LimiteTotal)
            .Select(c =>
            {
                var razao = c.LimiteUtilizado / c.LimiteTotal;
                var cheia = razao >= 0.995m;
                var nome = $"{c.Banco} · {c.Descricao}";
                var linhas = new List<LinhaDeDetalhe>
                {
                    new("Limite usado", Brl(c.LimiteUtilizado)),
                    new("Limite total", Brl(c.LimiteTotal)),
                    new("Em conta", Brl(c.SaldoEmConta)),
                };
                if (c.AplicadoBloqueado != 0)
                {
                    linhas.Add(new("Aplicado bloqueado", Brl(c.AplicadoBloqueado)));
                }

                var rotulo = nome + (c.AplicadoBloqueado != 0 ? " · bloqueado" : string.Empty);
                return new LinhaComBarra(
                    rotulo, string.Empty, (cheia ? "⚠ " : string.Empty) + Texto.Porcento(razao),
                    new(0, Math.Clamp(razao, 0, 1), cheia ? "TesCritico" : "TesNeutro"), cheia,
                    new($"{nome} ({c.Empresa})", linhas))
                { Aberta = abertos.Contains(rotulo) };
            })];
        var semLimite = caixa.Dados.Contas.Where(c => c.LimiteTotal == 0).ToList();
        RodapeDosBancos = $"{semLimite.Count} sem limite: {Comp(semLimite.Sum(c => c.SaldoEmConta))} em conta · bloqueado {Comp(caixa.AplicadoBloqueado)}";
    }

    // cascata do cenário (mockup v2 aprovado em 25/09/2026): cada barra abre a memória de cálculo
    private void MontarCascata()
    {
        var caixa = _caixa!;
        var (p, t) = (_noErp!, _cenario!);
        var recebido = p.Entradas.Sum();
        var lancado = p.Saidas.Sum() - p.TotalDeAtrasados;
        var quais = _simulacao.Premissas.Atrasados switch
        {
            PagamentoDeAtrasados.Nenhum => "rolando",
            PagamentoDeAtrasados.MaisDeTrintaDias => "> 30 dias",
            _ => "todos",
        };
        (string Nome, string Apoio, decimal Valor, bool Total, bool Estimativa, AbaDaMemoria Aba)[] passos =
        [
            ("Hoje", "saldo " + Dm(caixa.Dados.Contas[0].Data), caixa.CaixaDeHoje, true, false, AbaDaMemoria.Hoje),
            ("A receber", "medições", recebido, false, false, AbaDaMemoria.AReceber),
            ("Contas", "lançadas", -lancado, false, false, AbaDaMemoria.ContasLancadas),
            ("Só o ERP", "sem atrasados", caixa.CaixaDeHoje + recebido - lancado, true, false, AbaDaMemoria.Fim),
            ("Atrasados", quais, -p.TotalDeAtrasados, false, false, AbaDaMemoria.Atrasados),
            ("Não", "lançado", -t.GastoEstimado.Sum(), false, true, AbaDaMemoria.NaoLancado),
            ("Novas", "medições", t.MedicaoEstimada.Sum(), false, true, AbaDaMemoria.NovasMedicoes),
            ("Em " + Dm(caixa.Fim), "semana 13", t.Saldo[Semanas - 1], true, false, AbaDaMemoria.Fim),
        ];
        var acumulado = 0m;
        var trechos = passos.Select(x =>
        {
            var de = x.Total ? 0 : acumulado;
            var ate = x.Total ? x.Valor : acumulado + x.Valor;
            acumulado = ate;
            return (Passo: x, De: de, Ate: ate);
        }).ToList();
        var minimo = Math.Min(0, trechos.Min(x => Math.Min(x.De, x.Ate)));
        var maximo = Math.Max(0, trechos.Max(x => Math.Max(x.De, x.Ate)));
        var amplitude = maximo - minimo == 0 ? 1 : maximo - minimo;
        decimal Posicao(decimal v) => (v - minimo) / amplitude;
        Cascata = [.. trechos.Select(x =>
        {
            var (passo, valor) = (x.Passo, x.Passo.Valor);
            var entra = passo.Aba is AbaDaMemoria.AReceber or AbaDaMemoria.NovasMedicoes;
            var cor = passo.Total ? valor < 0 ? "TesCritico" : "TesSaldo" : entra ? "TesEntradas" : "TesSaidas";
            return new LinhaComBarra(
                $"{passo.Nome} {passo.Apoio}", passo.Estimativa ? "estimativa" : string.Empty,
                (!passo.Total && valor >= 0 ? "+" : string.Empty) + Brl(valor),
                new(Posicao(Math.Min(x.De, x.Ate)), Posicao(Math.Max(x.De, x.Ate)), cor, passo.Estimativa, Marca: Posicao(0)),
                passo.Total && valor < 0,
                abrir: new RelayCommand(() => Gaveta.Abrir(passo.Aba)));
        })];
        TituloDaCascata = TextosDaTesouraria.TituloDaCascata(caixa, _simulacao, t);
    }

    private void MontarMeses()
    {
        var dados = _caixa!.Dados;
        var meses = dados.Realizado;
        if (meses.Count == 0)
        {
            TituloDoMes = "Resultado de caixa por mês";
            SubtituloDoMes = "Sem movimentação no período.";
            Meses = [];
            return;
        }

        var liquidos = meses.Select(m => m.Entradas - m.Saidas).ToList();
        var minimo = Math.Min(0, liquidos.Min());
        var maximo = Math.Max(0, liquidos.Max());
        var amplitude = maximo - minimo == 0 ? 1 : maximo - minimo;
        var zero = -minimo / amplitude;
        var mesmoAno = meses.Select(m => m.Mes.Year).Distinct().Count() == 1;
        var abertos = Meses.Where(m => m.Aberta).Select(m => m.Nome).ToHashSet(StringComparer.Ordinal);
        Meses = [.. meses.Select((m, i) =>
        {
            var liquido = liquidos[i];
            var parcial = m.Mes.Year == dados.Hoje.Year && m.Mes.Month == dados.Hoje.Month;
            var posicao = (liquido - minimo) / amplitude;
            var nome = Texto.Mes(m.Mes) + (parcial ? "*" : string.Empty);
            return new LinhaComBarra(
                nome, string.Empty, Brl(liquido),
                new(Math.Min(zero, posicao), Math.Max(zero, posicao), liquido >= 0 ? "TesPositivo" : "TesCritico", Esmaecido: parcial, Marca: zero),
                liquido < 0,
                new(Texto.Mes(m.Mes) + (parcial ? $" (parcial, até {Dm(dados.Hoje)})" : string.Empty),
                [
                    new("Entradas", Brl(m.Entradas), "TesEntradas"),
                    new("Saídas", Brl(m.Saidas), "TesSaidas"),
                    new("Resultado", Brl(liquido)),
                ]))
            { Aberta = abertos.Contains(nome) };
        })];
        TituloDoMes = $"Vermelho em {liquidos.Count(v => v < 0)} dos últimos {meses.Count} meses";
        SubtituloDoMes = "Entradas − saídas do mês"
            + (mesmoAno ? ", " + meses[0].Mes.Year.ToString(CultureInfo.InvariantCulture) : string.Empty) + " · * parcial";
    }

    private void MontarDestinos()
    {
        const int maiores = 5;
        const string demais = "Demais";
        var grupos = _caixa!.Dados.PagarGrupos;
        var total = grupos.Sum(g => g.Valor);
        if (total == 0)
        {
            TituloDoDestino = "Para onde vai o dinheiro";
            Destinos = [];
            return;
        }

        var topo = grupos.Where(g => g.Nome != demais).Take(maiores).ToList();
        List<GrupoDeDespesa> lista = [.. topo, new(demais, total - topo.Sum(g => g.Valor))];
        var maximo = lista.Max(g => g.Valor);
        Destinos = [.. lista.Select(g => new LinhaComBarra(
            g.Nome, string.Empty, Comp(g.Valor),
            new(0, maximo == 0 ? 0 : Math.Clamp(g.Valor / maximo, 0, 1), g.Nome == demais ? "TesNeutro" : "TesSaidas"),
            detalhe: new(g.Nome,
            [
                new("Nas 13 semanas", Brl(g.Valor)),
                new("do total lançado", Texto.Porcento(g.Valor / total)),
            ])))];
        var maior = topo.Count > 0 ? topo[0] : lista[0];
        TituloDoDestino = $"{maior.Nome} é {Texto.Porcento(maior.Valor / total)} do que está lançado";
    }
}
