using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>Contratos › Medições a receber (docs/telas/areceber.md).</summary>
public sealed partial class AcompanhamentoViewModel : TelaViewModel
{
    private const int EventosNaTela = 8;

    private readonly PortasDoAcompanhamento _portas;
    private readonly HashSet<string> _secoesAbertas = new(StringComparer.Ordinal);
    private readonly Stack<FichaDoAcompanhamento> _anteriores = new();
    private AnaliseDoAcompanhamento? _analise;
    private bool _todasAsAtualizacoes;
    private int _mes = -1;

    public AcompanhamentoViewModel(PortasDoAcompanhamento portas)
    {
        _portas = portas;
        Erp = new(portas, () => CarregarCommand.ExecuteAsync(null));
    }

    public AtualizacaoDoErpViewModel Erp { get; }

    public Detalhe Premissas => TextosDoAcompanhamento.Premissas;

    /// <summary>A leitura dos documentos da ficha aberta.</summary>
    public Task Documentos { get; private set; } = Task.CompletedTask;

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Carimbo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool MostrandoPremissas { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorDeContratos> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDaEsteira { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<QuadroDaEsteira> Quadros { get; set; } = [];

    [ObservableProperty]
    public partial string SubtituloDasAtualizacoes { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemAtualizacoes))]
    public partial IReadOnlyList<DiaDeAtualizacoes> Atualizacoes { get; set; } = [];

    [ObservableProperty]
    public partial bool HaMaisAtualizacoes { get; set; }

    [ObservableProperty]
    public partial string RotuloDasAtualizacoes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SubtituloDosRecebimentos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Recebimentos { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDosContratos { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ItemDeContratos> Contratos { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoMensal { get; set; } = string.Empty;

    [ObservableProperty]
    public partial GraficoDeColunas Mensal { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMes))]
    public partial Detalhe? DetalheDoMes { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FichaAberta), nameof(RotuloDeVoltar))]
    public partial FichaDoAcompanhamento? Ficha { get; set; }

    public bool FichaAberta => Ficha is not null;

    public string RotuloDeVoltar => _anteriores.Count > 0 ? "← Voltar à lista" : "← Medições a receber";

    public bool TemMes => DetalheDoMes is not null;

    public bool SemAtualizacoes => Atualizacoes.Count == 0;

    public override bool Voltar()
    {
        if (Ficha is null)
        {
            return false;
        }

        Ficha = _anteriores.TryPop(out var anterior) ? anterior : null;
        OnPropertyChanged(nameof(RotuloDeVoltar));
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var estado = Erp.ConsultarAsync(cancelamento);
        var resposta = await _portas.Leitor.ObterAsync(cancelamento);
        if (Aceitar(resposta))
        {
            _analise = new AnaliseDoAcompanhamento(resposta.Valor);
            Montar();
            TemDados = true;
        }

        await estado;
    }

    private static string Medicoes(int n) => TextosDeContratos.Plural(n, "medição", "medições");

    private static string Processos(int n) => TextosDeContratos.Plural(n, "processo", "processos");

    private void Montar()
    {
        var analise = _analise!;
        var textos = new TextosDoAcompanhamento(analise);
        Manchete = textos.Manchete;
        Carimbo = textos.Carimbo;
        Indicadores = textos.Indicadores();
        TituloDaEsteira = textos.TituloDaEsteira;
        Quadros = MontarEsteira(analise, textos);
        SubtituloDasAtualizacoes = textos.SubtituloDasAtualizacoes;
        MontarAtualizacoes();
        SubtituloDosRecebimentos = textos.SubtituloDosRecebimentos;
        Recebimentos = textos.Recebimentos(Abrir);
        TituloDosContratos = textos.TituloDosContratos;
        Contratos = Abertos.Manter(Contratos, textos.Contratos());
        TituloDoMensal = textos.TituloDoMensal;
        _mes = _mes < analise.Dados.Mensal.Count ? _mes : -1;
        MontarMensal(textos);
    }

    private void MontarMensal(TextosDoAcompanhamento textos)
    {
        Mensal = textos.Mensal(_mes);
        DetalheDoMes = _mes < 0 ? null : textos.Mes(_analise!.Dados.Mensal[_mes]);
    }

    private SecaoDaEsteira Secao(string chave, string? nome, string quantidade, IReadOnlyList<ItemDeContratos> cartoes, IReadOnlyList<decimal> valores)
    {
        var secao = new SecaoDaEsteira(
            chave,
            nome,
            $"{TextosDeContratos.SemSimbolo(valores.Sum())} · {quantidade}",
            cartoes,
            cartoes.Count > SecaoDaEsteira.CartoesNaTela ? TextosDoAcompanhamento.RotuloDoResto(valores) : string.Empty)
        {
            Aberta = _secoesAbertas.Contains(chave),
        };
        secao.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SecaoDaEsteira.Aberta))
            {
                _ = secao.Aberta ? _secoesAbertas.Add(chave) : _secoesAbertas.Remove(chave);
            }
        };
        return secao;
    }

    private SecaoDaEsteira DeMedicoes(TextosDoAcompanhamento textos, string chave, string? nome, IReadOnlyList<LinhaAReceber> linhas) =>
        Secao(
            chave,
            nome,
            Medicoes(linhas.Count),
            [.. linhas.Select(l => textos.Cartao(l, new RelayCommand(() => AbrirMedicao(l))))],
            [.. linhas.Select(l => l.Valor)]);

    private SecaoDaEsteira DeProcessos(TextosDoAcompanhamento textos, string chave, string nome, IReadOnlyList<ProcessoDeReajuste> processos) =>
        Secao(
            chave,
            nome,
            Processos(processos.Count),
            [.. processos.Select(p => textos.CartaoDoProcesso(p, new RelayCommand(() => AbrirProcesso(p))))],
            [.. processos.Select(p => p.Valor)]);

    private IReadOnlyList<QuadroDaEsteira> MontarEsteira(AnaliseDoAcompanhamento analise, TextosDoAcompanhamento textos)
    {
        QuadroDaEsteira DeEtapa(string grupo, string nome, EtapaDaEsteira etapa, string chave)
        {
            var linhas = analise.NaEtapa(etapa);
            return new(
                grupo, nome, Moeda.Compacto(linhas.Sum(l => l.Valor)), Medicoes(linhas.Count),
                [DeMedicoes(textos, chave, null, linhas)]);
        }

        var emAnalise = analise.NaEtapa(EtapaDaEsteira.EmAnalise);
        var empenho = analise.NaEtapa(EtapaDaEsteira.AguardandoEmpenho);
        var pagamento = analise.NaEtapa(EtapaDaEsteira.AguardandoPagamento);
        List<LinhaAReceber> orgao = [.. emAnalise, .. empenho, .. pagamento];
        return
        [
            DeEtapa("Na empresa · ainda sem protocolo", "Em preparação na obra", EtapaDaEsteira.EmPreparacao, "e1"),
            DeEtapa(string.Empty, "Falta protocolar", EtapaDaEsteira.FaltaProtocolar, "e2"),
            new("No órgão · SOP / prefeitura", "No órgão", Moeda.Compacto(orgao.Sum(l => l.Valor)), Medicoes(orgao.Count),
            [
                DeMedicoes(textos, "e3", "Protocolada · em análise", emAnalise),
                DeMedicoes(textos, "e4", "Aguardando empenho", empenho),
                DeMedicoes(textos, "e5", "Aguardando pagamento", pagamento),
            ]),
            new(
                "Reajustes · sem previsão de recebimento",
                "Reajustes a receber",
                Moeda.Compacto(analise.Processos.Sum(p => p.Valor)),
                Processos(analise.Processos.Count),
                [
                    DeProcessos(textos, "rs", "Sem protocolo", analise.ReajustesSemProtocolo),
                    DeProcessos(textos, "rn", "Na SOP (Suite)", analise.ReajustesNaSop),
                ],
                textos.LinhaDosPagos,
                analise.Pagos().Count > 0 ? new RelayCommand(AbrirPagos) : null),
        ];
    }

    private void MontarAtualizacoes()
    {
        var eventos = _analise!.Dados.Eventos;
        var abertos = Atualizacoes.SelectMany(d => d.Itens).Where(i => i.Aberto).Select(i => i.Chave).ToHashSet(StringComparer.Ordinal);
        var dias = new TextosDoAcompanhamento(_analise).Atualizacoes(_todasAsAtualizacoes ? eventos.Count : EventosNaTela, Abrir);
        foreach (var item in dias.SelectMany(d => d.Itens))
        {
            item.Aberto = abertos.Contains(item.Chave);
        }

        Atualizacoes = dias;
        HaMaisAtualizacoes = eventos.Count > EventosNaTela;
        RotuloDasAtualizacoes = _todasAsAtualizacoes ? "Mostrar menos" : $"Ver todas as {eventos.Count} atualizações";
    }

    [RelayCommand]
    private void AlternarAtualizacoes()
    {
        _todasAsAtualizacoes = !_todasAsAtualizacoes;
        MontarAtualizacoes();
    }

    [RelayCommand]
    private void AlternarPremissas() => MostrandoPremissas = !MostrandoPremissas;

    [RelayCommand]
    private void SelecionarMes(int indice)
    {
        _mes = _mes == indice ? -1 : indice;
        MontarMensal(new(_analise!));
    }

    [RelayCommand]
    private void VoltarDaFicha() => Voltar();

    // Uma atualização ou recebimento só abre a medição que ainda está a receber.
    private RelayCommand? Abrir(int medicao) =>
        _analise?.Linha(medicao) is { } linha ? new RelayCommand(() => AbrirMedicao(linha)) : null;

    private void Mostrar(FichaDoAcompanhamento ficha, bool daLista = false)
    {
        if (daLista && Ficha is { } atual)
        {
            _anteriores.Push(atual);
        }
        else
        {
            _anteriores.Clear();
        }

        Ficha = ficha;
        OnPropertyChanged(nameof(RotuloDeVoltar));
    }

    private void AbrirMedicao(LinhaAReceber linha)
    {
        // Reajuste abre o processo inteiro.
        if (linha.Dados.Tipo == TipoDeMedicao.Reajuste && _analise!.ProcessoDa(linha.Dados.Id) is { } processo)
        {
            AbrirProcesso(processo);
            return;
        }

        var textos = new TextosDoAcompanhamento(_analise!);
        var notas = new BlocoDaFicha("Notas fiscais (Informakon)") { Texto = "carregando…" };
        var recebimentos = new BlocoDaFicha("Recebimentos encontrados no ERP") { Texto = "carregando…" };
        Mostrar(new()
        {
            Titulo = TextosDoAcompanhamento.TituloDaMedicao(linha.Dados),
            Subtitulo = TextosDoAcompanhamento.SubtituloDaMedicao(linha.Dados),
            Aviso = TextosDoAcompanhamento.AvisoDaMedicao(linha.Inconsistencia),
            Marcos = TextosDoAcompanhamento.LinhaDoTempo(linha),
            Datas = textos.Datas(linha),
            Blocos = [notas, recebimentos],
        });
        Documentos = Task.WhenAll(LerNotasAsync(linha.Dados, notas), LerRecebimentosAsync(linha.Dados.Id, recebimentos));
    }

    private async Task LerNotasAsync(MedicaoAReceber medicao, BlocoDaFicha bloco)
    {
        try
        {
            var resposta = await _portas.Documentos.NotasAsync(medicao.Id, CancellationToken.None);
            if (!resposta.Sucesso)
            {
                bloco.Texto = "Não foi possível ler as notas. " + resposta.Falha!.Mensagem;
                return;
            }

            bloco.Linhas = TextosDoAcompanhamento.Notas(medicao, resposta.Valor);
            bloco.Texto = resposta.Valor.Count == 0 ? "Nenhuma nota do Informakon ligada a esta medição." : string.Empty;
        }
        catch (RespostaAntigaException)
        {
            // A sessão mudou: a ficha vai ser descartada com a tela.
        }
    }

    private async Task LerRecebimentosAsync(int medicao, BlocoDaFicha bloco)
    {
        try
        {
            var resposta = await _portas.Documentos.RecebimentosAsync(medicao, CancellationToken.None);
            if (!resposta.Sucesso)
            {
                bloco.Texto = "Não foi possível ler os recebimentos. " + resposta.Falha!.Mensagem;
                return;
            }

            bloco.Linhas = TextosDoAcompanhamento.RecebimentosNoErp(resposta.Valor);
            bloco.Texto = resposta.Valor.Count == 0 ? "Nenhum recebimento desta medição no ERP até agora." : string.Empty;
        }
        catch (RespostaAntigaException)
        {
            // A sessão mudou: a ficha vai ser descartada com a tela.
        }
    }

    private void AbrirProcesso(ProcessoDeReajuste processo)
    {
        var textos = new TextosDoAcompanhamento(_analise!);
        var ficha = new FichaDoAcompanhamento
        {
            Titulo = $"{processo.Obra} · reajuste",
            Subtitulo = TextosDoAcompanhamento.SubtituloDoProcesso(processo),
            Aviso = processo.SemProtocolo
                ? "Reajuste sem protocolo: ainda não foi pedido à SOP. Enquanto não houver protocolo, não há como receber. "
                    + "Quem lança medições informa o protocolo em Lançamentos › Medições."
                : string.Empty,
            Marcos = TextosDoAcompanhamento.LinhaDoTempo(processo),
            Datas = textos.Datas(processo),
            Blocos =
            [
                new($"{TextosDeContratos.Plural(processo.Linhas.Count, "BM", "BMs")} neste processo · {Texto.Reais(processo.Valor)}")
                {
                    Linhas = TextosDoAcompanhamento.BmsDoProcesso(processo),
                },
            ],
            Observacao = textos.ObservacaoDoReajuste,
            RotuloDaAcao = processo.SemProtocolo ? string.Empty : "Copiar NUP e abrir no Suite",
        };
        if (processo.Protocolo is { } protocolo)
        {
            ficha.Acao = new AsyncRelayCommand(() => ConsultarNoSuiteAsync(ficha, protocolo));
        }

        Mostrar(ficha);
    }

    private async Task ConsultarNoSuiteAsync(FichaDoAcompanhamento ficha, string protocolo)
    {
        var endereco = new Uri("https://suite.ce.gov.br/consultar-processo/" + string.Concat(protocolo.Where(char.IsAsciiDigit)));
        ficha.Mensagem = await _portas.Suite.AbrirAsync(protocolo, endereco)
            ? $"NUP {protocolo} copiado; a consulta no Suite abriu no navegador."
            : $"NUP {protocolo} copiado, mas não foi possível abrir o navegador.";
    }

    private void AbrirPagos()
    {
        var textos = new TextosDoAcompanhamento(_analise!);
        Mostrar(new()
        {
            Titulo = "Reajustes pagos",
            Subtitulo = textos.SubtituloDosPagos,
            Blocos =
            [
                new(string.Empty)
                {
                    Linhas = [.. _analise!.Pagos().Select(p => TextosDoAcompanhamento.Pago(p, new RelayCommand(() => AbrirPago(p))))],
                },
            ],
        });
    }

    private void AbrirPago(ProcessoPago pago) => Mostrar(
        new()
        {
            Titulo = $"{pago.Obra} · reajuste pago",
            Subtitulo = TextosDoAcompanhamento.SubtituloDoPago(pago),
            Blocos = [new(string.Empty) { Linhas = TextosDoAcompanhamento.BmsPagos(pago) }],
            Observacao = "Conferido à mão: o ERP ainda não identifica sozinho o pagamento de reajuste.",
        },
        daLista: true);
}
