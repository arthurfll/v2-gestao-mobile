using System.Collections.ObjectModel;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

/// <summary>Lançamento diário do saldo bancário (docs/telas/saldo.md).</summary>
public sealed partial class SaldoViewModel : TelaViewModel
{
    private readonly ILeitorDeSaldo _leitor;
    private readonly IGravadorDeSaldo _gravador;
    private readonly IDialogos _dialogos;
    private readonly Usuario _usuario;
    private DiaDeSaldo? _dia;
    private bool _preenchendo;

    public SaldoViewModel(
        ILeitorDeSaldo leitor, IGravadorDeSaldo gravador, ICadastroDeContasBancarias cadastro, IDialogos dialogos,
        TimeProvider relogio, Usuario usuario)
    {
        (_leitor, _gravador, _dialogos, _usuario) = (leitor, gravador, dialogos, usuario);
        Hoje = FusoDaEmpresa.Hoje(relogio).ToDateTime(TimeOnly.MinValue);
        _preenchendo = true;
        DataEscolhida = Hoje;
        _preenchendo = false;
        Contas = new ContasBancariasViewModel(
            cadastro, dialogos, usuario, () => Sujo, texto => Mensagem = texto, () => CarregarCommand.ExecuteAsync(null));
    }

    public ContasBancariasViewModel Contas { get; }

    /// <summary>Não se lança dia futuro.</summary>
    public DateTime Hoje { get; }

    [ObservableProperty]
    public partial DateTime DataEscolhida { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Situacao), nameof(TemAvisoDeDia))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Sujo { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool TemErroDeDigitacao { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Salvando { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<EmpresaViewModel> Empresas { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<Indicador> Indicadores { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<DiaLancado> Dias { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SemHistorico))]
    public partial IReadOnlyList<LinhaDeHistorico> Historico { get; set; } = [];

    public ObservableCollection<AjusteViewModel> Ajustes { get; } = [];

    public override bool TemAlteracaoPendente => Sujo;

    public bool PodeEditar => _dia?.PodeEditar ?? false;

    public bool SemAjustes => Ajustes.Count == 0;

    public bool SemHistorico => Historico.Count == 0;

    public string Situacao => _dia switch
    {
        null => string.Empty,
        _ when Sujo => "Não salvo",
        { Lancado: true } d => "Salvo"
            + (d.SalvoPor is null ? string.Empty : $" por {d.SalvoPor}")
            + (d.SalvoEm is { } quando ? $" · {Formato.DataHora(quando)}" : string.Empty),
        _ => "Dia não lançado",
    };

    public bool PodeCopiar => PodeEditar && _dia?.DataAnterior is not null;

    public string RotuloDeCopiar => _dia?.DataAnterior is { } d ? $"↺ Copiar de {Formato.Data(d)}" : string.Empty;

    public bool TemAvisoDeDia => _dia is { Lancado: false } && PodeEditar && !Sujo;

    public string AvisoDeDiaNaoLancado => _dia is null ? string.Empty
        : $"O dia {Formato.Data(_dia.Data)} ainda não foi lançado."
            + (_dia.DataAnterior is { } d ? $" Use “Copiar de {Formato.Data(d)}” e ajuste só o que mudou." : string.Empty);

    private DateOnly Data => DateOnly.FromDateTime(DataEscolhida);

    private bool PodeSalvar => PodeEditar && Sujo && !TemErroDeDigitacao && !Salvando && Ajustes.All(a => !a.Invalido);

    public override void Descartar() => Sujo = false;

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var data = Data;
        var resposta = await _leitor.ObterDiaAsync(data, cancelamento);
        // Quem começou a digitar durante a atualização não perde o que digitou; resposta de outro dia é descartada.
        if (data != Data || (Sujo && _dia?.Data == data) || !Aceitar(resposta))
        {
            return;
        }

        Preencher(resposta.Valor, copiarAnterior: false);
        var historico = await _leitor.ObterHistoricoAsync(cancelamento);
        Historico = historico.Sucesso ? [.. historico.Valor.Select(LinhaDeHistorico.De)] : [];
    }

    partial void OnDataEscolhidaChanged(DateTime oldValue, DateTime newValue)
    {
        if (!_preenchendo && oldValue.Date != newValue.Date)
        {
            _ = TrocarDiaAsync(oldValue);
        }
    }

    private async Task TrocarDiaAsync(DateTime anterior)
    {
        if (Sujo && !await _dialogos.ConfirmarAsync(
            "Alterações não salvas", "Há alterações não salvas. Trocar de dia mesmo assim?", "Trocar", "Continuar editando"))
        {
            _preenchendo = true;
            DataEscolhida = anterior;
            _preenchendo = false;
            return;
        }

        // Os valores do outro dia saem da tela: nunca se mostra um dia com a data de outro.
        Sujo = false;
        Mensagem = null;
        TemDados = false;
        _dia = null;
        await CarregarCommand.ExecuteAsync(null);
    }

    private void Preencher(DiaDeSaldo dia, bool copiarAnterior)
    {
        var abertas = Empresas.SelectMany(e => e.Contas).Where(c => c.Aberta).Select(c => c.Conta.Id).ToHashSet();
        var totaisAbertos = Empresas.Where(e => e.TotalAberto).Select(e => e.Titulo).ToHashSet();
        _preenchendo = true;
        _dia = dia;
        Empresas = [.. DadosDaConta.Empresas
            .Where(nome => dia.Contas.Any(c => c.Empresa == nome))
            .Select(nome => new EmpresaViewModel(nome, [.. dia.Contas.Where(c => c.Empresa == nome)
                .Select(c => new ContaViewModel(c, copiarAnterior, !dia.PodeEditar, Alterado) { Aberta = abertas.Contains(c.Id) })]))];
        foreach (var empresa in Empresas)
        {
            empresa.TotalAberto = totaisAbertos.Contains(empresa.Titulo);
        }

        // Copiar o dia anterior troca só os valores das contas; os ajustes digitados continuam.
        if (!copiarAnterior)
        {
            Ajustes.Clear();
            foreach (var a in dia.Ajustes)
            {
                Ajustes.Add(Ajuste(a.Id, a.Descricao, Formato.Numero(a.Valor)));
            }

            Sujo = false;
            Dias = [.. dia.DiasLancados.Select(d => new DiaLancado(
                Formato.Data(d), d == dia.Data, new RelayCommand(() => DataEscolhida = d.ToDateTime(TimeOnly.MinValue))))];
        }

        _preenchendo = false;
        Recalcular();
        TemDados = true;
        OnPropertyChanged(nameof(PodeEditar));
        OnPropertyChanged(nameof(Situacao));
        OnPropertyChanged(nameof(PodeCopiar));
        OnPropertyChanged(nameof(RotuloDeCopiar));
        OnPropertyChanged(nameof(TemAvisoDeDia));
        OnPropertyChanged(nameof(AvisoDeDiaNaoLancado));
        SalvarCommand.NotifyCanExecuteChanged();
    }

    private AjusteViewModel Ajuste(int? id, string descricao, string valor) => new(
        id, descricao, valor, !PodeEditar, PodeEditar && (_usuario.Superadmin || id is null), Alterado, Remover);

    private void Alterado()
    {
        if (_preenchendo)
        {
            return;
        }

        Sujo = true;
        Mensagem = null;
        Recalcular();
    }

    private void Recalcular()
    {
        if (_dia is null)
        {
            return;
        }

        // Todas as empresas são recalculadas: sem curto-circuito.
        TemErroDeDigitacao = Empresas.Select(e => e.Recalcular()).ToList().Contains(true);
        var somaDosAjustes = Ajustes.Sum(a => a.Numero ?? 0);
        var atuais = IndicadoresDeSaldo.Calcular(Empresas.SelectMany(e => e.Contas).Select(c => c.Valores), somaDosAjustes);
        // Como na web, a base de comparação recebe a mesma soma dos ajustes de hoje.
        var antes = IndicadoresDeSaldo.Calcular(_dia.Contas.Select(c => c.Anterior ?? ValoresDeSaldo.Zero), somaDosAjustes);
        var data = _dia.Contas.Any(c => c.Anterior is not null) ? _dia.DataAnterior : null;
        Indicadores =
        [
            Indicador.Criar("Saldo em conta", atuais.SaldoEmConta, antes.SaldoEmConta, data),
            Indicador.Criar("Limite disponível", atuais.LimiteDisponivel, antes.LimiteDisponivel, data),
            Indicador.Criar("Saldo com limite (c/ ajustes)", atuais.SaldoComLimite, antes.SaldoComLimite, data),
            Indicador.Criar("Aplicado bloqueado", atuais.AplicadoBloqueado, antes.AplicadoBloqueado, data),
        ];
        OnPropertyChanged(nameof(SemAjustes));
        SalvarCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void CopiarAnterior()
    {
        if (_dia?.DataAnterior is not { } data)
        {
            return;
        }

        Preencher(_dia, copiarAnterior: true);
        Sujo = true;
        Mensagem = $"Valores de {Formato.Data(data)} copiados — ajuste o que mudou";
    }

    [RelayCommand]
    private void AdicionarAjuste()
    {
        Ajustes.Add(Ajuste(null, string.Empty, "0,00"));
        Alterado();
    }

    private void Remover(AjusteViewModel ajuste)
    {
        Ajustes.Remove(ajuste);
        Alterado();
    }

    [RelayCommand(CanExecute = nameof(PodeSalvar))]
    private async Task SalvarAsync(CancellationToken cancelamento)
    {
        var dia = _dia!;
        var contas = Empresas.SelectMany(e => e.Contas).ToList();
        var emBranco = contas.Where(c => c.EmBranco).ToList();
        if (emBranco.Count > 0 && !await _dialogos.ConfirmarAsync(
            "Contas em branco",
            $"{emBranco.Count} conta(s) estão em branco e serão gravadas com ZERO:\n"
                + string.Join('\n', emBranco.Select(c => $"• {c.Nome}")) + "\n\nContinuar?",
            "Continuar", "Cancelar"))
        {
            return;
        }

        var gravacao = GravacaoDoDia.Montar(
            dia,
            [.. contas.Select(c => new LinhaDeSaldo(c.Conta.Id, c.Valores))],
            [.. Ajustes.Select(a => new AjusteDoDia(a.Id, a.Descricao.Trim(), a.Numero!.Value))],
            _usuario.Superadmin);
        Salvando = true;
        try
        {
            var resposta = await _gravador.SalvarDiaAsync(gravacao, cancelamento);
            if (!resposta.Sucesso)
            {
                Mensagem = resposta.Falha!.Mensagem;
                return;
            }

            Sujo = false;
            await CarregarCommand.ExecuteAsync(null);
            Mensagem = resposta.Valor.Mensagem;
        }
        finally
        {
            Salvando = false;
        }
    }
}
