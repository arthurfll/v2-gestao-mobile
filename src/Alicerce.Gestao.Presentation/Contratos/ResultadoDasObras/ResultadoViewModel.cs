using System.Globalization;
using System.Windows.Input;
using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>Contratos › Resultado das obras (docs/telas/resultado.md).</summary>
public sealed partial class ResultadoViewModel(ILeitorDoResultado leitor) : TelaViewModel
{
    private const string TituloDaTela = "Resultado das obras";
    private const string FormatoDoMes = "yyyy-MM";

    private readonly EscolhasDoResultado _escolhas = new();
    private DadosDoResultado? _dados;
    private ModeloDoResultado? _modelo;
    private bool _montando;

    [ObservableProperty]
    public partial string Titulo { get; set; } = TituloDaTela;

    [ObservableProperty]
    public partial string Manchete { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Atualizado { get; set; } = string.Empty;

    [ObservableProperty]
    public partial Detalhe? SobreOsCustos { get; set; }

    [ObservableProperty]
    public partial bool MostraSobreOsCustos { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Tipos { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Vistas { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Escolha> Periodos { get; set; } = [];

    [ObservableProperty]
    public partial string TextoDoPeriodo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool PeriodoLivre { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> OpcoesDeMes { get; set; } = [];

    [ObservableProperty]
    public partial Opcao? De { get; set; }

    [ObservableProperty]
    public partial Opcao? Ate { get; set; }

    [ObservableProperty]
    public partial bool TemOcultas { get; set; }

    [ObservableProperty]
    public partial string RotuloDasOcultas { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ObrasOcultas { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<IndicadorViewModel> Cartoes { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemLista))]
    public partial PainelDeObras? Lista { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemEmpresa))]
    public partial PainelDaEmpresa? Empresa { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EmDetalhe), nameof(NasListas))]
    public partial PainelDaObra? Obra { get; set; }

    public bool TemLista => Lista is not null;

    public bool TemEmpresa => Empresa is not null;

    public bool EmDetalhe => Obra is not null;

    public bool NasListas => Obra is null;

    public override bool Voltar()
    {
        if (_escolhas.Obra is null)
        {
            return false;
        }

        FecharObra();
        return true;
    }

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var resposta = await leitor.ObterAsync(cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        _dados = resposta.Valor;
        PrepararModelo();
        Montar();
        TemDados = true;
    }

    partial void OnDeChanged(Opcao? value) => EscolherMes(value, de: true);

    partial void OnAteChanged(Opcao? value) => EscolherMes(value, de: false);

    private static string Chave(DateOnly mes) => mes.ToString(FormatoDoMes, CultureInfo.InvariantCulture);

    private void EscolherMes(Opcao? opcao, bool de)
    {
        // A lista de escolha anula a seleção enquanto troca as opções: isso não é uma escolha.
        if (_montando || opcao?.Chave is not { } chave)
        {
            return;
        }

        var mes = DateOnly.ParseExact(chave, FormatoDoMes, CultureInfo.InvariantCulture);
        if (mes == (de ? _escolhas.De : _escolhas.Ate))
        {
            return;
        }

        if (de)
        {
            _escolhas.De = mes;
        }
        else
        {
            _escolhas.Ate = mes;
        }

        if (_escolhas.De > _escolhas.Ate)
        {
            (_escolhas.De, _escolhas.Ate) = (_escolhas.Ate, _escolhas.De);
        }

        Refazer();
    }

    // Sem "Mostrar todas", os contratos ocultos saem de tudo: lista, finalizadas e empresa.
    private void PrepararModelo() => _modelo = new ModeloDoResultado(_escolhas.TodasAsObras ? _dados! : _dados!.SemOcultos());

    [RelayCommand]
    private void AlternarOcultas()
    {
        _escolhas.TodasAsObras = !_escolhas.TodasAsObras;
        PrepararModelo();
        Refazer();
    }

    [RelayCommand]
    private void AlternarSobreOsCustos() => MostraSobreOsCustos = !MostraSobreOsCustos;

    [RelayCommand]
    private void FecharObra()
    {
        _escolhas.FecharObra();
        Montar();
    }

    private void Refazer()
    {
        _escolhas.EsquecerMeses();
        Montar();
    }

    private ICommand Abrir(int contrato) => new RelayCommand(() =>
    {
        _escolhas.AbrirObra(contrato);
        Montar();
    });

    private Escolha Opcional<T>(string rotulo, T valor, T atual, Action<T> escolher) => new(
        rotulo,
        EqualityComparer<T>.Default.Equals(valor, atual),
        new RelayCommand(() =>
        {
            if (!EqualityComparer<T>.Default.Equals(valor, atual))
            {
                escolher(valor);
                Refazer();
            }
        }));

    private void Montar()
    {
        var modelo = _modelo!;
        // O contrato saiu dos dados: não se abre um detalhamento quebrado.
        if (_escolhas.Obra is { } aberta && modelo.Contrato(aberta) is null)
        {
            _escolhas.FecharObra();
        }

        if (!modelo.VeEscritorio && _escolhas.Vista == VistaDoResultado.Empresa)
        {
            _escolhas.Vista = VistaDoResultado.EmExecucao;
        }

        _escolhas.De ??= ModeloDoResultado.Inicio;
        _escolhas.Ate ??= modelo.UltimoMes;
        var recorte = new RecorteDoResultado(modelo, _escolhas.Tipo, _escolhas.Periodo, _escolhas.De.Value, _escolhas.Ate.Value);
        var contrato = _escolhas.Obra is { } id ? modelo.Contrato(id) : null;
        MontarFiltros(recorte, contrato);
        MontarAvisos(modelo);

        if (contrato is not null)
        {
            var (quadro, painel) = PainelDaObra.Montar(recorte, contrato, _escolhas);
            Mostrar(contrato.Nome, quadro, obra: Preservar(painel));
        }
        else if (_escolhas.Vista == VistaDoResultado.Empresa)
        {
            var (quadro, painel) = PainelDaEmpresa.Montar(recorte, _escolhas, Abrir);
            if (Empresa is { } antes)
            {
                Abertos.Manter(antes.Cascata, painel.Cascata);
                Abertos.Manter(antes.Outras, painel.Outras);
            }

            Mostrar(TituloDaTela, quadro, empresa: painel);
        }
        else
        {
            var listas = new MontagemDasListas(recorte, Abrir);
            var (quadro, painel) = _escolhas.Vista == VistaDoResultado.Finalizadas ? listas.Finalizadas() : listas.EmExecucao();
            if (Lista is { } antes)
            {
                Abertos.Manter(antes.Itens, painel.Itens);
            }

            Mostrar(TituloDaTela, quadro, lista: painel);
        }
    }

    private PainelDaObra Preservar(PainelDaObra painel)
    {
        if (Obra is { } antes && Titulo == _modelo!.Contrato(_escolhas.Obra!.Value)!.Nome)
        {
            Abertos.Manter(antes.Categorias, painel.Categorias);
            Abertos.Manter(antes.Fornecedores, painel.Fornecedores);
        }

        return painel;
    }

    private void Mostrar(
        string titulo, QuadroDoResultado quadro, PainelDeObras? lista = null, PainelDaEmpresa? empresa = null, PainelDaObra? obra = null)
    {
        Titulo = titulo;
        Manchete = quadro.Manchete;
        var abertos = Cartoes.Where(c => c.Aberto).Select(c => c.Rotulo).ToHashSet(StringComparer.Ordinal);
        foreach (var cartao in quadro.Indicadores)
        {
            cartao.Aberto = abertos.Contains(cartao.Rotulo);
        }

        Cartoes = quadro.Indicadores;
        Lista = lista;
        Empresa = empresa;
        Obra = obra;
    }

    private void MontarFiltros(RecorteDoResultado recorte, ContratoNoResultado? contrato)
    {
        var modelo = recorte.Modelo;
        Tipos =
        [
            Opcional("Econômica", TipoDeAnalise.Economica, _escolhas.Tipo, v => _escolhas.Tipo = v),
            Opcional("Financeira", TipoDeAnalise.Financeira, _escolhas.Tipo, v => _escolhas.Tipo = v),
        ];
        List<Escolha> vistas =
        [
            Opcional("Em execução", VistaDoResultado.EmExecucao, _escolhas.Vista, v => _escolhas.Vista = v),
            Opcional("Finalizadas", VistaDoResultado.Finalizadas, _escolhas.Vista, v => _escolhas.Vista = v),
        ];
        if (modelo.VeEscritorio)
        {
            vistas.Add(Opcional("Geral (empresa)", VistaDoResultado.Empresa, _escolhas.Vista, v => _escolhas.Vista = v));
        }

        Vistas = vistas;
        Escolha Periodo(string rotulo, TipoDePeriodo valor) => Opcional(rotulo, valor, _escolhas.Periodo, v => _escolhas.Periodo = v);
        Periodos =
        [
            Periodo(contrato is null ? "Desde jan/25" : "Toda a obra", TipoDePeriodo.Tudo),
            Periodo(modelo.Ano.ToString(CultureInfo.InvariantCulture), TipoDePeriodo.Ano),
            Periodo((modelo.Ano - 1).ToString(CultureInfo.InvariantCulture), TipoDePeriodo.AnoAnterior),
            Periodo("Últimos 12 meses", TipoDePeriodo.DozeMeses),
            Periodo("Escolher…", TipoDePeriodo.Livre),
        ];

        _montando = true;
        PeriodoLivre = _escolhas.Periodo == TipoDePeriodo.Livre;
        if (OpcoesDeMes.Count != modelo.Meses.Count)
        {
            OpcoesDeMes = [.. modelo.Meses.Select(m => new Opcao(Chave(m), Texto.Mes(m)))];
        }

        De = OpcoesDeMes.FirstOrDefault(o => o.Chave == Chave(_escolhas.De!.Value));
        Ate = OpcoesDeMes.FirstOrDefault(o => o.Chave == Chave(_escolhas.Ate!.Value));
        _montando = false;
        TextoDoPeriodo = DescreverPeriodo(recorte, contrato);
    }

    private static string DescreverPeriodo(RecorteDoResultado recorte, ContratoNoResultado? contrato)
    {
        var modelo = recorte.Modelo;
        var (de, ate) = contrato is null ? recorte.Janela : recorte.JanelaDaObra(contrato.Id);
        var texto = contrato is not null && recorte.Periodo == TipoDePeriodo.Tudo
            ? $"toda a obra · gráfico desde {Texto.Mes(de)}"
            : $"{Texto.Mes(de)} a {Texto.Mes(ate)}";
        texto += " · meses fechados";
        if (recorte.PeriodoAnterior is not null)
        {
            texto += $" · comparação: mesmo período de {modelo.Ano - 1}";
        }

        if (recorte.Economica && modelo.UltimoMesEconomico < modelo.UltimoMes)
        {
            var faltam = modelo.Meses.Where(m => m > modelo.UltimoMesEconomico).Select(Texto.Mes);
            texto += $" · ⚠ {string.Join(", ", faltam)} ainda sem as medições lançadas: fica fora da Econômica até lançar";
        }

        return texto;
    }

    private void MontarAvisos(ModeloDoResultado modelo)
    {
        Atualizado = $"atualizado {_dados!.Hoje.ToString("dd'/'MM", CultureInfo.InvariantCulture)}";
        var fora = _dados.CentrosExcluidos;
        SobreOsCustos = new(
            "custos desde jan/25",
            [],
            "Os custos no banco de dados começam em jan/2025. Obras que começaram antes só têm o resultado a partir daí. Só meses fechados."
                + (fora.Count > 0 ? "\n\nCentros fora dos números (filtro do Administrador):\n· " + string.Join("\n· ", fora) : string.Empty));
        var ocultas = _dados.Contratos.Where(k => !k.ApareceNoPadrao).Select(k => k.Nome).ToList();
        TemOcultas = ocultas.Count > 0;
        var plural = ocultas.Count > 1 ? "s" : string.Empty;
        RotuloDasOcultas = _escolhas.TodasAsObras
            ? "✓ Mostrando todas as obras"
            : $"Mostrar todas as obras ({ocultas.Count} oculta{plural})";
        ObrasOcultas = "Ocultas por padrão (definidas pelo Administrador): " + string.Join(", ", ocultas);
    }
}
