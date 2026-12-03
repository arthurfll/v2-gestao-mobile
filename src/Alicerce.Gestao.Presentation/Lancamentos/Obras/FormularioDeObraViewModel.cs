using System.Globalization;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Obras;

/// <summary>Formulário de obra e da regra de retenção dela (docs/telas/obras.md).</summary>
public sealed partial class FormularioDeObraViewModel : ObservableObject
{
    private readonly PortasDeObras _portas;
    private readonly Usuario _usuario;
    private readonly Func<Task> _aoSalvar;
    private readonly Action _fechar;
    private IReadOnlyList<CentroDeCusto> _todos = [];
    private RascunhoDeObra _rascunho;
    private bool _montando = true;

    public FormularioDeObraViewModel(
        ApoioDeMedicoes apoio, ObraCadastrada? obra, PortasDeObras portas, Usuario usuario, Func<Task> aoSalvar, Action fechar)
    {
        (_portas, _usuario, _aoSalvar, _fechar) = (portas, usuario, aoSalvar, fechar);
        _rascunho = obra is null ? RascunhoDeObra.Nova() : RascunhoDeObra.De(obra);
        var contratos = apoio.Contratos.Select(k => new Opcao(Chave(k.Id), k.Nome)).ToList();
        // Contrato finalizado não vem no apoio, mas a obra dele continua dele.
        if (obra is not null && apoio.Contratos.All(k => k.Id != obra.ContratoId))
        {
            contratos.Add(new(Chave(obra.ContratoId), obra.Contrato));
        }

        Contratos = contratos;
        Orgaos = [.. new[] { OrgaoDaObra.Edificacoes, OrgaoDaObra.Rodovias, OrgaoDaObra.Outro }
            .Select(o => new Opcao(o.ToString(), RotulosDeObra.Orgao(o)))];
        Robos = [new("1", "Atualiza automaticamente"), new("0", "Manual")];
        Situacoes = _rascunho.PodeInativar(usuario.Superadmin) ? [new("1", "Ativa"), new("0", "Inativa")] : [new("1", "Ativa")];
        Regimes = [.. Enum.GetValues<RegimeDeRetencao>().Select(r => new Opcao(r.ToString(), RotulosDeObra.Regime(r)))];
        Titulo = obra?.Nome ?? "Nova obra";
        MontarCentros();
        _montando = false;
    }

    public string Titulo { get; }

    public IReadOnlyList<Opcao> Contratos { get; }

    public IReadOnlyList<Opcao> Orgaos { get; }

    public IReadOnlyList<Opcao> Robos { get; }

    public IReadOnlyList<Opcao> Situacoes { get; }

    public IReadOnlyList<Opcao> Regimes { get; }

    public bool SituacaoTravada => !_rascunho.PodeInativar(_usuario.Superadmin);

    [ObservableProperty]
    public partial bool Sujo { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Salvando { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMensagem))]
    public partial string? Mensagem { get; set; }

    public bool TemMensagem => Mensagem is not null;

    [ObservableProperty]
    public partial IReadOnlyList<CentroMarcavel> Centros { get; set; } = [];

    public bool EscolhaOContrato => _rascunho.ContratoId is null;

    public bool MostraCentros => !EscolhaOContrato;

    public Opcao? Contrato
    {
        get => Contratos.FirstOrDefault(c => c.Chave == Chave(_rascunho.ContratoId ?? 0));
        set
        {
            if (Escolheu(value, Contrato))
            {
                Alterar(_rascunho with { ContratoId = int.Parse(value!.Chave!, CultureInfo.InvariantCulture) });
                MontarCentros();
            }
        }
    }

    public Opcao? Orgao
    {
        get => Orgaos.First(o => o.Chave == _rascunho.Orgao.ToString());
        set
        {
            if (Escolheu(value, Orgao))
            {
                Alterar(_rascunho with { Orgao = Enum.Parse<OrgaoDaObra>(value!.Chave!) });
            }
        }
    }

    public Opcao? Robo
    {
        get => Robos[_rascunho.Automacao ? 0 : 1];
        set
        {
            if (Escolheu(value, Robo))
            {
                Alterar(_rascunho with { Automacao = value!.Chave == "1" });
            }
        }
    }

    public Opcao? Situacao
    {
        get => Situacoes.FirstOrDefault(s => s.Chave == (_rascunho.Ativa ? "1" : "0"));
        set
        {
            if (Escolheu(value, Situacao))
            {
                Alterar(_rascunho with { Ativa = value!.Chave == "1" });
            }
        }
    }

    public Opcao? Regime
    {
        get => Regimes.First(r => r.Chave == _rascunho.Regime.ToString());
        set
        {
            if (Escolheu(value, Regime))
            {
                Alterar(_rascunho with { Regime = Enum.Parse<RegimeDeRetencao>(value!.Chave!) });
            }
        }
    }

    public string Nome
    {
        get => _rascunho.Nome;
        set => Digitar(_rascunho.Nome, value, v => _rascunho with { Nome = v });
    }

    public string Codigo
    {
        get => _rascunho.Codigo;
        set => Digitar(_rascunho.Codigo, value, v => _rascunho with { Codigo = v });
    }

    public string Pct
    {
        get => _rascunho.Pct;
        set => Digitar(_rascunho.Pct, value, v => _rascunho with { Pct = v });
    }

    public string AliqIss
    {
        get => _rascunho.AliqIss;
        set => Digitar(_rascunho.AliqIss, value, v => _rascunho with { AliqIss = v });
    }

    public string AliqInss
    {
        get => _rascunho.AliqInss;
        set => Digitar(_rascunho.AliqInss, value, v => _rascunho with { AliqInss = v });
    }

    public string AliqIr
    {
        get => _rascunho.AliqIr;
        set => Digitar(_rascunho.AliqIr, value, v => _rascunho with { AliqIr = v });
    }

    public bool PorPercentual => _rascunho.Regime == RegimeDeRetencao.PercentualFixo;

    public bool PorServico => _rascunho.Regime == RegimeDeRetencao.PorServico;

    public bool NumeroInvalido => _rascunho.TemNumeroInvalido;

    private bool PodeSalvar => _rascunho.PodeSalvar && !Salvando;

    /// <summary>Os centros são pedidos a cada abertura: os vínculos mudam quando se grava.</summary>
    public async Task CarregarCentrosAsync(CancellationToken cancelamento)
    {
        var resposta = await _portas.Centros.ListarCentrosAsync(cancelamento);
        if (!resposta.Sucesso)
        {
            Mensagem = "Falha ao carregar os centros de custo.";
            return;
        }

        _todos = resposta.Valor;
        MontarCentros();
    }

    private static string Chave(int numero) => numero.ToString(CultureInfo.InvariantCulture);

    private bool Escolheu(Opcao? nova, Opcao? atual) => !_montando && nova is not null && nova.Chave != atual?.Chave;

    private void Digitar(string atual, string? novo, Func<string, RascunhoDeObra> aplicar)
    {
        if (!_montando && (novo ?? string.Empty) != atual)
        {
            Alterar(aplicar(novo ?? string.Empty));
        }
    }

    private void Alterar(RascunhoDeObra novo)
    {
        _rascunho = novo;
        Sujo = true;
        Mensagem = null;
        OnPropertyChanged(string.Empty);
        SalvarCommand.NotifyCanExecuteChanged();
    }

    private void MontarCentros()
    {
        var principal = _rascunho.Centros.Count > 0 ? _rascunho.Centros[0].Sk : 0;
        Centros =
        [
            .. _rascunho.OpcoesDeCentro(_todos).Select(c => new CentroMarcavel(
                c, _rascunho.Centros.Any(x => x.Sk == c.Sk), _rascunho.CentroTravado(c.Sk, _usuario.Superadmin), c.Sk == principal,
                Alternar)),
        ];
    }

    private void Alternar(CentroDeCusto centro)
    {
        Alterar(_rascunho.Alternar(centro));
        MontarCentros();
    }

    [RelayCommand(CanExecute = nameof(PodeSalvar))]
    private async Task SalvarAsync(CancellationToken cancelamento)
    {
        var dados = _rascunho.ParaDados(_usuario.Superadmin);
        Salvando = true;
        Mensagem = null;
        try
        {
            var falha = _rascunho.Original is { } original
                ? (await _portas.Gravador.AlterarAsync(original.Id, dados, cancelamento)).Falha
                : (await _portas.Gravador.CriarAsync(dados, cancelamento)).Falha;
            if (falha is not null)
            {
                Mensagem = falha.Mensagem;
                return;
            }

            Sujo = false;
            await _aoSalvar();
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
            Sujo = false;
            _fechar();
        }
    }
}
