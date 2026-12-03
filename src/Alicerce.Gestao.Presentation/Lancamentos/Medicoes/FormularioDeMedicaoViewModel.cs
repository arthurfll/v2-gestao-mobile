using System.Globalization;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <summary>Formulário de uma medição, nova ou existente (docs/telas/medicoes.md).</summary>
public sealed partial class FormularioDeMedicaoViewModel : TelaViewModel
{
    private const int MesesPassados = 120;
    private const int MesesFuturos = 3;

    private readonly ApoioDeMedicoes _apoio;
    private readonly int? _id;
    private readonly PortasDeMedicoes _portas;
    private readonly Func<string, Task> _aoSalvar;
    private readonly Action _fechar;
    private RascunhoDeMedicao _rascunho;
    private IReadOnlyList<NotaLigada> _notas = [];
    private CancellationTokenSource? _previa;
    private bool _montando;

    public FormularioDeMedicaoViewModel(
        ApoioDeMedicoes apoio, int? id, RascunhoDeMedicao? inicial, PortasDeMedicoes portas, Func<string, Task> aoSalvar,
        Action fechar)
    {
        (_apoio, _id, _portas, _aoSalvar, _fechar) = (apoio, id, portas, aoSalvar, fechar);
        _rascunho = inicial ?? new RascunhoDeMedicao();
        Tipos = [new(nameof(TipoDeMedicao.Medicao), "Medição"), new(nameof(TipoDeMedicao.Reajuste), "Reajuste")];
        Status = [.. apoio.Status.Select(s => new Opcao(Chave(s.Id), s.Descricao + (s.Protocolada ? " (recebe até 30 dias)" : string.Empty)))];
        Montar();
        if (id is null)
        {
            TemDados = true;
            PedirPrevia();
        }
    }

    public bool Nova => _id is null;

    public bool PodeEditar => _apoio.PodeEditar;

    public bool SomenteLeitura => !PodeEditar;

    [ObservableProperty]
    public partial bool Sujo { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Salvando { get; set; }

    public IReadOnlyList<Opcao> Tipos { get; }

    public IReadOnlyList<Opcao> Status { get; }

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Obras { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Competencias { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Opcao> Regimes { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<ServicoViewModel> Servicos { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeEvento> Historico { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErrosDeCalculo), nameof(ErrosDeCalculo), nameof(Partes), nameof(TemPartes))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial CalculoDeRetencao? Calculo { get; set; }

    /// <summary>A prévia pedida por último; os testes esperam por ela.</summary>
    public Task Previa { get; private set; } = Task.CompletedTask;

    private ObraCadastrada? ObraEscolhida => _apoio.Obras.FirstOrDefault(o => o.Id == _rascunho.ObraId);

    private RegimeDeRetencao Regime => _rascunho.RegimeEfetivo(ObraEscolhida);

    private bool DePrefeitura => ObraEscolhida?.Orgao == OrgaoDaObra.Outro;

    public string Titulo => Nova ? "Nova medição"
        : $"{ObraEscolhida?.Nome} · BM {(_rascunho.Bm.Length > 0 ? _rascunho.Bm : "—")}";

    public Opcao? Obra
    {
        get => Obras.FirstOrDefault(o => o.Chave == Chave(_rascunho.ObraId ?? 0));
        set
        {
            if (Escolheu(value, Obra))
            {
                Alterar(_rascunho.ComObra(int.Parse(value!.Chave!, CultureInfo.InvariantCulture)));
                MontarRegimes();
            }
        }
    }

    public Opcao? Tipo
    {
        get => Tipos.First(t => t.Chave == _rascunho.Tipo.ToString());
        set
        {
            if (Escolheu(value, Tipo))
            {
                Alterar(_rascunho with { Tipo = Enum.Parse<TipoDeMedicao>(value!.Chave!) });
            }
        }
    }

    public Opcao? Competencia
    {
        get => Competencias.FirstOrDefault(c => c.Chave == Chave(_rascunho.Competencia));
        set
        {
            if (Escolheu(value, Competencia))
            {
                Alterar(_rascunho with { Competencia = DateOnly.ParseExact(value!.Chave!, "yyyy-MM-dd", CultureInfo.InvariantCulture) });
            }
        }
    }

    public Opcao? StatusEscolhido
    {
        get => Status.FirstOrDefault(s => s.Chave == Chave(_rascunho.IdStatus));
        set
        {
            if (Escolheu(value, StatusEscolhido))
            {
                Alterar(_rascunho with { IdStatus = int.Parse(value!.Chave!, CultureInfo.InvariantCulture) });
            }
        }
    }

    public Opcao? RegimeEscolhido
    {
        get => Regimes.FirstOrDefault(r => r.Chave == Regime.ToString());
        set
        {
            if (Escolheu(value, RegimeEscolhido))
            {
                Alterar(_rascunho with { Regime = Enum.Parse<RegimeDeRetencao>(value!.Chave!) });
            }
        }
    }

    public string Bm
    {
        get => _rascunho.Bm;
        set => Digitar(_rascunho.Bm, value, v => _rascunho with { Bm = v });
    }

    public string Valor
    {
        get => _rascunho.Valor;
        set => Digitar(_rascunho.Valor, value, v => _rascunho with { Valor = v });
    }

    public string Protocolo
    {
        get => _rascunho.Protocolo;
        set => Digitar(_rascunho.Protocolo, value, v => _rascunho with { Protocolo = v });
    }

    public string StatusDoProcesso
    {
        get => _rascunho.StatusProcesso;
        set => Digitar(_rascunho.StatusProcesso, value, v => _rascunho with { StatusProcesso = v });
    }

    public string Nf
    {
        get => _rascunho.Nf;
        set => Digitar(_rascunho.Nf, value, v => _rascunho with { Nf = v });
    }

    public string Entrega
    {
        get => _rascunho.Entrega;
        set => Digitar(_rascunho.Entrega, value, v => _rascunho with { Entrega = v });
    }

    public string EmpenhoPago
    {
        get => _rascunho.EmpenhoPago;
        set => Digitar(_rascunho.EmpenhoPago, value, v => _rascunho with { EmpenhoPago = v });
    }

    public string EmpenhoPendente
    {
        get => _rascunho.EmpenhoPendente;
        set => Digitar(_rascunho.EmpenhoPendente, value, v => _rascunho with { EmpenhoPendente = v });
    }

    public string Observacao
    {
        get => _rascunho.Observacao;
        set => Digitar(_rascunho.Observacao, value, v => _rascunho with { Observacao = v });
    }

    public string Pct
    {
        get => _rascunho.Pct;
        set => Digitar(_rascunho.Pct, value, v => _rascunho with { Pct = v });
    }

    public string RetencaoInformada
    {
        get => _rascunho.RetencaoInformada;
        set => Digitar(_rascunho.RetencaoInformada, value, v => _rascunho with { RetencaoInformada = v });
    }

    public bool NotaPaga
    {
        get => _rascunho.NotaPaga;
        set
        {
            if (value != _rascunho.NotaPaga)
            {
                Alterar(_rascunho with { NotaPaga = value });
            }
        }
    }

    public string ExplicacaoDoStatus => DePrefeitura
        ? "Obra sem SOP: o prazo de recebimento segue o status (protocolada = até 30 dias; demais = até 60). Número de protocolo é opcional."
        : "Obra da SOP: conta como protocolada (até 30 dias) pelo status ou se já tiver número de protocolo; senão, até 60 dias.";

    public string DicaDoProtocolo => DePrefeitura ? "opcional (prefeitura)" : string.Empty;

    public bool PedeEntrega => DePrefeitura && (_apoio.Status.FirstOrDefault(s => s.Id == _rascunho.IdStatus)?.Protocolada ?? false);

    public bool TemNotas => _notas.Count > 0;

    public string NotasLigadas => TemNotas ? TextosDeMedicao.NotasLigadas(_notas, _rascunho.ValorLido) : string.Empty;

    public bool PorPercentual => Regime == RegimeDeRetencao.PercentualFixo;

    public bool Informado => Regime == RegimeDeRetencao.Informado;

    public bool PorServico => Regime == RegimeDeRetencao.PorServico;

    public string DicaDoPercentual => ObraEscolhida?.Pct is { } p ? $"{Formato.Numero(p)} (padrão da obra)" : string.Empty;

    public string ExplicacaoDosServicos =>
        $"Distribua o valor da nota pelos serviços medidos na SOP. ISS {Formato.Numero(ObraEscolhida?.AliqIss ?? ObraCadastrada.IssPadrao)}% "
        + $"e IR {Formato.Numero(ObraEscolhida?.AliqIr ?? ObraCadastrada.IrPadrao)}% sobre a nota; "
        + $"INSS {Formato.Numero(ObraEscolhida?.AliqInss ?? ObraCadastrada.InssPadrao)}% sobre a base de cada serviço.";

    public string SomaDosServicos => Formato.Reais(_rascunho.SomaDosServicos);

    public bool ServicosConferem => _rascunho.ServicosConferem;

    public string ConferenciaDosServicos => ServicosConferem ? "OK" : "≠ nota";

    public bool TemErrosDeCalculo => Calculo is { Erros.Count: > 0 };

    public string ErrosDeCalculo => string.Join(' ', Calculo?.Erros ?? []);

    public IReadOnlyList<ParteDoCalculo> Partes
    {
        get
        {
            if (Calculo?.Retencao is not { } total)
            {
                return [];
            }

            var partes = new List<ParteDoCalculo>();
            if (Calculo.Iss is { } iss)
            {
                partes.Add(new("ISS", Formato.Reais(iss)));
            }

            if (Calculo.Inss is { } inss)
            {
                partes.Add(new($"INSS (base {Formato.Reais(Calculo.BaseInss ?? 0)})", Formato.Reais(inss)));
            }

            if (Calculo.Ir is { } ir)
            {
                partes.Add(new("IR", Formato.Reais(ir)));
            }

            var valor = _rascunho.ValorLido ?? 0;
            partes.Add(new("Total retido", Formato.Reais(total),
                valor == 0 ? string.Empty : $"{Formato.Numero(total / valor * 100)}% · líquido {Formato.Reais(valor - total)}"));
            return partes;
        }
    }

    public bool TemPartes => Partes.Count > 0;

    public string RotuloDeSalvar => Nova ? "Registrar medição" : "Salvar";

    private bool PodeSalvar => PodeEditar && TemDados && !Salvando && _rascunho.ObraId is > 0 && _rascunho.Competencia is not null
        && _rascunho.ValorLido is not null && Calculo is not { Erros.Count: > 0 };

    public override Task AtivarAsync() => CarregarCommand.ExecuteAsync(null);

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        if (_id is not { } id || Sujo)
        {
            return;
        }

        var resposta = await _portas.Leitor.ObterAsync(id, cancelamento);
        if (Sujo || !Aceitar(resposta))
        {
            return;
        }

        var detalhe = resposta.Valor;
        _rascunho = RascunhoDeMedicao.De(detalhe);
        _notas = detalhe.Notas;
        Historico = LinhaDeEvento.De(detalhe.Historico);
        TemDados = true;
        Montar();
        OnPropertyChanged(string.Empty);
        SalvarCommand.NotifyCanExecuteChanged();
        PedirPrevia();
    }

    private static string Chave(int numero) => numero.ToString(CultureInfo.InvariantCulture);

    private static string? Chave(DateOnly? mes) => mes?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    // A lista zera a seleção ao trocar as opções: nulo é ignorado.
    private bool Escolheu(Opcao? nova, Opcao? atual) => !_montando && nova is not null && nova.Chave != atual?.Chave;

    private void Digitar(string atual, string? novo, Func<string, RascunhoDeMedicao> aplicar)
    {
        if (!_montando && (novo ?? string.Empty) != atual)
        {
            Alterar(aplicar(novo ?? string.Empty));
        }
    }

    private void Alterar(RascunhoDeMedicao novo)
    {
        _rascunho = novo;
        Sujo = true;
        Mensagem = null;
        OnPropertyChanged(string.Empty);
        SalvarCommand.NotifyCanExecuteChanged();
        PedirPrevia();
    }

    private void Montar()
    {
        _montando = true;
        // Medição cadastrada a partir de uma nota do ERP: só as obras do contrato da nota (senão a nota não liga).
        Obras =
        [
            .. _apoio.Obras
                .Where(o => (o.Ativa || o.Id == _rascunho.ObraId)
                    && (_rascunho.ContratoDaNota is null || o.ContratoId == _rascunho.ContratoDaNota))
                .Select(o => new Opcao(Chave(o.Id), $"{o.Contrato} · {o.Nome}" + (string.IsNullOrEmpty(o.Codigo) ? string.Empty : $" ({o.Codigo})"))),
        ];
        var hoje = FusoDaEmpresa.Hoje(_portas.Relogio);
        var ultimo = new DateOnly(hoje.Year, hoje.Month, 1).AddMonths(MesesFuturos);
        var meses = Enumerable.Range(0, MesesPassados + MesesFuturos).Select(i => ultimo.AddMonths(-i)).ToList();
        if (_rascunho.Competencia is { } escolhido && !meses.Contains(escolhido))
        {
            meses.Add(escolhido);
        }

        Competencias = [.. meses.OrderDescending().Select(m => new Opcao(Chave(m), TextosDeMedicao.Competencia(m)))];
        Servicos =
        [
            .. _apoio.TiposDeServico.Select(t => new ServicoViewModel(
                t, _rascunho.Servicos.GetValueOrDefault(t.Id, string.Empty), SomenteLeitura, DigitarServico)),
        ];
        MontarRegimes();
        _montando = false;
    }

    private void MontarRegimes()
    {
        var antes = _montando;
        _montando = true;
        Regimes =
        [
            .. Enum.GetValues<RegimeDeRetencao>().Select(r => new Opcao(
                r.ToString(), RotulosDeObra.Regime(r) + (ObraEscolhida?.Regime == r ? " — padrão da obra" : string.Empty))),
        ];
        _montando = antes;
        OnPropertyChanged(nameof(RegimeEscolhido));
    }

    private void DigitarServico(int tipo, string texto)
    {
        var servicos = new Dictionary<int, string>(_rascunho.Servicos) { [tipo] = texto };
        Alterar(_rascunho with { Servicos = servicos });
    }

    private void PedirPrevia()
    {
        _previa?.Cancel();
        if (!_rascunho.PodeCalcular)
        {
            Calculo = null;
            return;
        }

        _previa = new CancellationTokenSource();
        Previa = CalcularAsync(_rascunho.ParaDados(ObraEscolhida), _previa.Token);
    }

    // Prévia do cálculo enquanto digita: quem calcula é o servidor.
    private async Task CalcularAsync(DadosDaMedicao dados, CancellationToken cancelamento)
    {
        try
        {
            await Task.Delay(_portas.Espera, cancelamento);
            var resposta = await _portas.Calculadora.CalcularAsync(dados, cancelamento);
            cancelamento.ThrowIfCancellationRequested();
            Calculo = resposta.Sucesso ? resposta.Valor : null;
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
        }
    }

    [RelayCommand(CanExecute = nameof(PodeSalvar))]
    private async Task SalvarAsync(CancellationToken cancelamento)
    {
        if (_rascunho.CampoIlegivel(ObraEscolhida) is { } campo)
        {
            Mensagem = $"Valor inválido em “{campo}”.";
            return;
        }

        var dados = _rascunho.ParaDados(ObraEscolhida);
        Salvando = true;
        Mensagem = null;
        try
        {
            if (_id is { } id)
            {
                var alteracao = await _portas.Gravador.AlterarAsync(id, dados, cancelamento);
                if (!alteracao.Sucesso || !alteracao.Valor)
                {
                    Mensagem = alteracao.Sucesso ? "Nada mudou." : alteracao.Falha!.Mensagem;
                    return;
                }
            }
            else
            {
                var criacao = await _portas.Gravador.CriarAsync(dados, cancelamento);
                if (!criacao.Sucesso)
                {
                    Mensagem = criacao.Falha!.Mensagem;
                    return;
                }
            }

            Sujo = false;
            await _aoSalvar(Nova ? "Medição registrada." : "Medição salva.");
        }
        finally
        {
            Salvando = false;
        }
    }

    [RelayCommand]
    private async Task FecharAsync()
    {
        if (!Sujo || await _portas.Dialogos.FecharSemSalvarAsync())
        {
            _previa?.Cancel();
            Sujo = false;
            _fechar();
        }
    }
}
