using System.Globalization;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Contratos.Relatorio;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.Relatorio;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Contratos.AReceber;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.Relatorio;

/// <summary>Contratos › Relatório de medições (docs/telas/relatorio-medicoes.md).</summary>
public sealed partial class RelatorioViewModel(ILeitorDoRelatorioDeMedicoes leitor, ILeitorDeDocumentosDaMedicao documentos)
    : TelaViewModel
{
    private FiltrosDoRelatorio _filtros = FiltrosDoRelatorio.Padrao;
    private OpcoesDoRelatorio? _opcoes;
    private RelatorioDeMedicoes? _relatorio;

    public FormularioDoRelatorio Formulario { get; } = new();

    /// <summary>A leitura dos recebimentos da ficha aberta.</summary>
    public Task Recebimentos { get; private set; } = Task.CompletedTask;

    public string Nota =>
        "Saldo líquido oficial da base do painel; bruto, retenção e recebido ERP ficam visíveis à parte. Nota fiscal "
        + "ligada é detalhe e não soma ao saldo. “Sem NFS ligada” é apenas informativo. O saldo oficial já considera a "
        + "participação prevista no contrato e não é bruto menos retenção e recebido.";

    [ObservableProperty]
    public partial bool MostrandoFiltros { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemAviso))]
    public partial string Aviso { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<string> Chips { get; set; } = [];

    /// <summary>Há resposta para os filtros aplicados.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemLinhas))]
    public partial bool TemResultado { get; set; }

    [ObservableProperty]
    public partial string Destaque { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ContextoDoDestaque { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<CartaoDoRelatorio> Cartoes { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDaLista { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Carimbo { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemLinhas))]
    public partial IReadOnlyList<GrupoDaLista> Grupos { get; set; } = [];

    [ObservableProperty]
    public partial string TituloDoRodape { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Rodape { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FichaAberta))]
    public partial FichaDoAcompanhamento? Ficha { get; set; }

    public bool FichaAberta => Ficha is not null;

    public bool TemAviso => Aviso.Length > 0;

    public bool SemLinhas => TemResultado && Grupos.Count == 0;

    public override bool Voltar()
    {
        if (Ficha is null)
        {
            return false;
        }

        Ficha = null;
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var pedido = _filtros;
        var resposta = await leitor.ObterAsync(pedido, cancelamento);

        // Os filtros mudaram enquanto a resposta vinha: ela é de outro recorte.
        if (pedido != _filtros || !Aceitar(resposta))
        {
            return;
        }

        _relatorio = resposta.Valor;

        // Opções iguais não refazem o formulário: o rascunho em preparo sobrevive à atualização.
        if (_opcoes is null || !Iguais(_opcoes, _relatorio.Opcoes))
        {
            _opcoes = _relatorio.Opcoes;
            Formulario.Carregar(_filtros, _opcoes);
        }

        Montar();
        TemDados = true;
    }

    private static bool Iguais(OpcoesDoRelatorio a, OpcoesDoRelatorio b) =>
        a.Contratos.SequenceEqual(b.Contratos) && a.Obras.SequenceEqual(b.Obras) && a.Competencias.SequenceEqual(b.Competencias);

    private void Montar()
    {
        var r = _relatorio!;
        Chips = TextosDoRelatorio.Chips(_filtros, _opcoes!);
        (Destaque, ContextoDoDestaque) = TextosDoRelatorio.Destaque(r);
        Cartoes = [.. Enum.GetValues<IndicadorDoRelatorio>().Select(i =>
        {
            var (rotulo, legenda) = TextosDoRelatorio.Cartao(i);
            return new CartaoDoRelatorio(
                rotulo, Formato.Reais(r.Totais.De(i)), legenda, _filtros.Indicador == i,
                new AsyncRelayCommand(() => FiltrarAsync(_filtros.Alternar(i))));
        })];
        TituloDaLista = $"{TextosDoRelatorio.TituloDaLista(_filtros.Indicador)} · {TextosDoRelatorio.Linhas(r.Lista.Quantidade)}";
        Carimbo = $"Extraído em {TextosDoRelatorio.DataHora(r.ExtraidoEm)}";
        Grupos = [.. r.Grupos.Select(g => new GrupoDaLista(
            g.Rotulo, $"Subtotal do recorte {Formato.Reais(g.Subtotal)}", g.Linhas.Select(l => Item(g, l))))];
        TituloDoRodape = $"Total do recorte · {TextosDoRelatorio.Linhas(r.Lista.Quantidade)}";
        Rodape = TextosDoRelatorio.Rodape(r.Lista);
        TemResultado = true;
    }

    private ItemDeContratos Item(GrupoDoRelatorio grupo, LinhaDoRelatorio linha)
    {
        var (status, detalhe) = TextosDoRelatorio.Status(linha);
        var tipo = linha.Tipo == TipoDeMedicao.Medicao ? "Medição" : "Reajuste";
        return new()
        {
            Chave = linha.Id.ToString(CultureInfo.InvariantCulture),
            Titulo = $"BM {linha.Bm?.ToString(CultureInfo.InvariantCulture) ?? "—"}",
            Subtitulo = $"{linha.Obra} · {TextosDoRelatorio.Mes(linha.Competencia)} · {tipo}",
            Complemento = $"{status} · {detalhe} · {TextosDoRelatorio.Idade(linha)}\n"
                + $"Bruto {Formato.Reais(linha.Bruto)} · Retenção {TextosDoRelatorio.Retencao(linha.Retencao)}\n"
                + $"Recebido ERP {Formato.Reais(linha.Recebido)} · NFS ligada: {TextosDoRelatorio.NotasDoCartao(linha)}",
            Valor = Formato.Reais(linha.Saldo),
            NotaDoValor = "A receber",

            // A cor segue as marcas do servidor; o texto da idade diz o mesmo.
            Cor = linha.Parado ? CoresDeContratos.Critico : linha.Alerta ? CoresDeContratos.Atencao : string.Empty,
            Acao = new RelayCommand(() => AbrirLinha(grupo, linha)),
        };
    }

    private void AbrirLinha(GrupoDoRelatorio grupo, LinhaDoRelatorio linha)
    {
        var recebimentos = new BlocoDaFicha("Recebimentos identificados no ERP") { Texto = "Carregando…" };
        Ficha = FichasDoRelatorio.DaLinha(grupo, linha, recebimentos);
        Recebimentos = LerRecebimentosAsync(linha, recebimentos);
    }

    private async Task LerRecebimentosAsync(LinhaDoRelatorio linha, BlocoDaFicha bloco)
    {
        try
        {
            var resposta = await documentos.RecebimentosAsync(linha.Id, CancellationToken.None);
            bloco.Texto = resposta.Sucesso
                ? FichasDoRelatorio.Recebimentos(linha.Tipo, resposta.Valor)
                : "Não foi possível ler os recebimentos. " + resposta.Falha!.Mensagem;
        }
        catch (RespostaAntigaException)
        {
            // A sessão mudou: a ficha vai ser descartada com a tela.
        }
    }

    // Filtros novos escondem o resultado antigo: números de um recorte nunca ficam sob os chips de outro.
    private Task FiltrarAsync(FiltrosDoRelatorio filtros)
    {
        var opcoes = _opcoes ?? OpcoesDoRelatorio.Vazias;
        Aviso = string.Empty;
        Formulario.Carregar(filtros, opcoes);
        if (filtros == _filtros)
        {
            return Task.CompletedTask;
        }

        _filtros = filtros;
        _relatorio = null;
        TemResultado = false;
        Grupos = [];
        Chips = TextosDoRelatorio.Chips(filtros, opcoes);
        Ficha = null;
        return CarregarCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private Task AplicarAsync()
    {
        var opcoes = _opcoes ?? OpcoesDoRelatorio.Vazias;
        var (filtros, aviso) = _filtros.Aplicar(Formulario.Rascunho(), opcoes);
        if (aviso is not null)
        {
            Formulario.Carregar(_filtros, opcoes);
            Aviso = aviso;
            return Task.CompletedTask;
        }

        MostrandoFiltros = false;
        return FiltrarAsync(filtros);
    }

    [RelayCommand]
    private Task LimparAsync()
    {
        MostrandoFiltros = false;
        return FiltrarAsync(FiltrosDoRelatorio.Padrao);
    }

    [RelayCommand]
    private void AlternarFiltros() => MostrandoFiltros = !MostrandoFiltros;

    [RelayCommand]
    private void AbrirFonte()
    {
        if (_relatorio is { } r)
        {
            Ficha = FichasDoRelatorio.FonteERegras(r);
        }
    }

    [RelayCommand]
    private void FecharFicha() => Voltar();
}
