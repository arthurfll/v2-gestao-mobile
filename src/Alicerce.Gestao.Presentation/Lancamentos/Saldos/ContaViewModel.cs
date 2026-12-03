using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

/// <summary>Uma conta no lançamento: recolhida mostra o saldo; aberta, os sete campos.</summary>
public sealed partial class ContaViewModel : ObservableObject
{
    public ContaViewModel(ContaDoDia conta, bool copiarAnterior, bool somenteLeitura, Action alterado)
    {
        Conta = conta;
        var origem = copiarAnterior ? conta.Anterior ?? ValoresDeSaldo.Zero : conta.Valores;
        Campos = [.. Enum.GetValues<CampoDeSaldo>().Select(c => new CampoViewModel(
            c, origem is null ? string.Empty : Formato.Numero(origem[c]), conta.Anterior?[c], somenteLeitura, alterado))];
    }

    public ContaDoDia Conta { get; }

    public IReadOnlyList<CampoViewModel> Campos { get; }

    public string Nome => Conta.Nome;

    public string Gerente => $"Gerente: {Conta.Gerente ?? "—"}";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Seta))]
    public partial bool Aberta { get; set; }

    public string Seta => Aberta ? "▾" : "▸";

    [ObservableProperty]
    public partial string LimiteTotal { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string LimiteUtilizado { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SaldoComLimite { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool Negativo { get; set; }

    [ObservableProperty]
    public partial bool ComErro { get; set; }

    public bool EmBranco => Campos.All(c => c.EmBranco);

    /// <summary>Valores do que está digitado; texto inválido entra como zero.</summary>
    public ValoresDeSaldo Valores => ValoresDeSaldo.De(c => Campos[(int)c].Numero ?? 0);

    /// <summary>Recalcula a linha e devolve as mensagens de erro dela.</summary>
    public IReadOnlyList<string> Recalcular()
    {
        var valores = Valores;
        var erros = ValidacaoDeSaldo.Validar(valores, Campos.Where(c => c.Numero is null).Select(c => c.Campo).ToHashSet());
        foreach (var campo in Campos)
        {
            campo.Estado = erros.Campos.Contains(campo.Campo) ? EstadoDoCampo.Erro
                : campo.Anterior is { } a && ValoresDeSaldo.Mudou(valores[campo.Campo], a) ? EstadoDoCampo.Mudou
                : EstadoDoCampo.Digitavel;
        }

        LimiteTotal = Formato.Reais(valores.LimiteTotal);
        LimiteUtilizado = Formato.Reais(valores.LimiteUtilizado);
        SaldoComLimite = Formato.Reais(valores.SaldoComLimite);
        Negativo = valores.SaldoComLimite < 0;
        ComErro = erros.Campos.Count > 0;
        return [.. erros.Mensagens.Select(m => $"{Nome}: {m}")];
    }

    [RelayCommand]
    private void Alternar() => Aberta = !Aberta;
}
