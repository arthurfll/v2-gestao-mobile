using System.Globalization;
using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Estoques;

/// <summary>Lançamentos › Estoque das obras (docs/telas/estoque.md).</summary>
public sealed partial class EstoqueViewModel : TelaViewModel
{
    private const int MesesOferecidos = 24;

    private readonly ILeitorDeEstoque _leitor;
    private readonly IGravadorDeEstoque _gravador;
    private readonly IDialogos _dialogos;
    private MesDeEstoque? _mes;
    private bool _preenchendo;

    public EstoqueViewModel(ILeitorDeEstoque leitor, IGravadorDeEstoque gravador, IDialogos dialogos, TimeProvider relogio)
    {
        (_leitor, _gravador, _dialogos) = (leitor, gravador, dialogos);
        var hoje = FusoDaEmpresa.Hoje(relogio);
        var atual = new DateOnly(hoje.Year, hoje.Month, 1);
        // Não se lança mês futuro: a lista termina no mês atual.
        Meses = [.. Enumerable.Range(0, MesesOferecidos).Select(i => Opcao(atual.AddMonths(-i)))];
        _preenchendo = true;
        Mes = Meses[0];
        _preenchendo = false;
    }

    public IReadOnlyList<Opcao> Meses { get; }

    [ObservableProperty]
    public partial Opcao? Mes { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Situacao), nameof(TemAvisoDeMes))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Sujo { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Salvando { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<ContratoNoEstoque> Contratos { get; set; } = [];

    [ObservableProperty]
    public partial string Total { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string RotuloDoTotal { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? Comparacao { get; set; }

    [ObservableProperty]
    public partial bool Subiu { get; set; }

    [ObservableProperty]
    public partial bool Caiu { get; set; }

    [ObservableProperty]
    public partial string Preenchidas { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemInvalidos), nameof(AvisoDeInvalidos))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial int Invalidos { get; set; }

    public override bool TemAlteracaoPendente => Sujo;

    public bool PodeEditar => _mes?.PodeEditar ?? false;

    public bool PodeCopiar => PodeEditar && _mes!.Obras.Any(o => o.Anterior is not null);

    public bool SemObras => TemDados && Contratos.Count == 0;

    public bool TemInvalidos => Invalidos > 0;

    public string AvisoDeInvalidos => $"{Invalidos} valor(es) inválido(s): use número maior ou igual a zero.";

    public string Situacao => _mes switch
    {
        null => string.Empty,
        _ when Sujo => "Não salvo",
        { Lancado: true } m => "Salvo"
            + (m.SalvoPor is null ? string.Empty : $" por {m.SalvoPor}")
            + (m.SalvoEm is { } quando ? $" · {Formato.DataHora(quando)}" : string.Empty),
        _ => "Mês não lançado",
    };

    public bool TemAvisoDeMes => _mes is { Lancado: false } && PodeEditar && !Sujo;

    public string AvisoDeMes => _mes is null ? string.Empty
        : $"O estoque de {Texto.Mes(_mes.Mes)} ainda não foi lançado."
            + (PodeCopiar ? " Use “Copiar do último mês” e ajuste só o que mudou." : string.Empty)
            + " Obra em branco não é gravada; obra sem estoque, digite 0.";

    private IEnumerable<ObraViewModel> Obras => Contratos.SelectMany(c => c.Obras);

    private bool PodeSalvar => PodeEditar && Sujo && Invalidos == 0 && !Salvando;

    public override void Descartar() => Sujo = false;

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        var mes = DoMes(Mes!);
        var resposta = await _leitor.ObterAsync(mes, cancelamento);
        // Quem começou a digitar durante a atualização não perde o que digitou.
        if (mes != DoMes(Mes!) || (Sujo && _mes?.Mes == mes) || !Aceitar(resposta))
        {
            return;
        }

        Preencher(resposta.Valor);
    }

    private static Opcao Opcao(DateOnly mes) =>
        new(mes.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Texto.Mes(mes));

    private static DateOnly DoMes(Opcao opcao) => DateOnly.ParseExact(opcao.Chave!, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    partial void OnMesChanged(Opcao? oldValue, Opcao? newValue)
    {
        if (!_preenchendo && oldValue is not null && newValue is not null && oldValue != newValue)
        {
            _ = TrocarMesAsync(oldValue);
        }
    }

    private async Task TrocarMesAsync(Opcao anterior)
    {
        if (Sujo && !await _dialogos.ConfirmarAsync(
            "Alterações não salvas", "Há alterações não salvas. Trocar de mês mesmo assim?", "Trocar", "Continuar editando"))
        {
            _preenchendo = true;
            Mes = anterior;
            _preenchendo = false;
            return;
        }

        Sujo = false;
        Mensagem = null;
        TemDados = false;
        _mes = null;
        await CarregarCommand.ExecuteAsync(null);
    }

    private void Preencher(MesDeEstoque mes)
    {
        _preenchendo = true;
        _mes = mes;
        Contratos = [.. mes.Obras.GroupBy(o => o.Contrato).Select(g => new ContratoNoEstoque(
            g.Key, $"{g.Count()} obra{(g.Count() > 1 ? "s" : string.Empty)}",
            [.. g.Select(o => new ObraViewModel(o, !mes.PodeEditar, Alterado))]))];
        RotuloDoTotal = $"Estoque total · {Texto.Mes(mes.Mes)}";
        Sujo = false;
        _preenchendo = false;
        TemDados = true;
        Recalcular();
        OnPropertyChanged(nameof(PodeEditar));
        OnPropertyChanged(nameof(PodeCopiar));
        OnPropertyChanged(nameof(SemObras));
        OnPropertyChanged(nameof(Situacao));
        OnPropertyChanged(nameof(TemAvisoDeMes));
        OnPropertyChanged(nameof(AvisoDeMes));
        SalvarCommand.NotifyCanExecuteChanged();
    }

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
        var obras = Obras.ToList();
        foreach (var obra in obras)
        {
            obra.Recalcular();
        }

        var total = obras.Sum(o => o.Valor.Numero ?? 0);
        var antes = obras.Sum(o => o.Obra.Anterior ?? 0);
        Total = Formato.Reais(total);
        var temAnterior = obras.Any(o => o.Obra.Anterior is not null);
        var igual = Math.Abs(total - antes) < 0.005m;
        Comparacao = !temAnterior ? null
            : igual ? "igual ao último lançamento"
            : $"{(total > antes ? "▲" : "▼")} {Formato.Reais(Math.Abs(total - antes))} vs último lançamento";
        Subiu = temAnterior && !igual && total > antes;
        Caiu = temAnterior && !igual && total < antes;
        Preenchidas = $"{obras.Count(o => !o.Valor.EmBranco)} de {obras.Count}";
        Invalidos = obras.Count(o => o.Valor.Invalido);
    }

    [RelayCommand]
    private void CopiarAnterior()
    {
        foreach (var obra in Obras.Where(o => o.Obra.Anterior is not null && o.Valor.EmBranco).ToList())
        {
            obra.Texto = Formato.Numero(obra.Obra.Anterior!.Value);
        }

        Sujo = true;
        Mensagem = "Valores do último mês copiados nas obras em branco — ajuste o que mudou";
    }

    [RelayCommand(CanExecute = nameof(PodeSalvar))]
    private async Task SalvarAsync(CancellationToken cancelamento)
    {
        // Em branco = não lançado: a obra não vai no envio.
        var gravacao = new GravacaoDeEstoque(_mes!.Mes, [.. Obras.Where(o => !o.Valor.EmBranco).Select(o => new LinhaDeEstoque(
            o.Obra.Id, o.Valor.Numero!.Value, string.IsNullOrWhiteSpace(o.Observacao) ? null : o.Observacao.Trim()))]);
        Salvando = true;
        try
        {
            var resposta = await _gravador.SalvarAsync(gravacao, cancelamento);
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
