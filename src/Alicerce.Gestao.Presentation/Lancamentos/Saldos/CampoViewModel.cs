using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

/// <summary>Uma célula digitável. O texto fica cru enquanto se digita e é reformatado ao sair do campo.</summary>
public sealed partial class CampoViewModel : ObservableObject
{
    private readonly Action _alterado;
    private string _texto;

    public CampoViewModel(CampoDeSaldo campo, string texto, decimal? anterior, bool somenteLeitura, Action alterado)
    {
        (Campo, Anterior, SomenteLeitura, _alterado) = (campo, anterior, somenteLeitura, alterado);
        _texto = texto;
    }

    public CampoDeSaldo Campo { get; }

    public decimal? Anterior { get; }

    public bool SomenteLeitura { get; }

    public string Rotulo => Rotulos.De(Campo);

    // O que na web é title vira uma linha visível sob o campo.
    public string? ValorAnterior => Anterior is { } a ? $"antes: {Formato.Reais(a)}" : null;

    public string Texto
    {
        get => _texto;
        set
        {
            if (SetProperty(ref _texto, value ?? string.Empty))
            {
                _alterado();
            }
        }
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ComErro), nameof(Mudou), nameof(Descricao))]
    public partial EstadoDoCampo Estado { get; set; }

    public bool ComErro => Estado == EstadoDoCampo.Erro;

    public bool Mudou => Estado == EstadoDoCampo.Mudou;

    // A informação não fica só na cor.
    public string Descricao => Estado switch
    {
        EstadoDoCampo.Erro => $"{Rotulo} (erro)",
        EstadoDoCampo.Mudou => $"{Rotulo} (mudou)",
        _ => Rotulo,
    };

    public decimal? Numero => LeitorDeNumero.Ler(Texto);

    public bool EmBranco => string.IsNullOrWhiteSpace(Texto);

    [RelayCommand]
    private void Formatar()
    {
        if (!SomenteLeitura && !EmBranco && Numero is { } numero)
        {
            Texto = Formato.Numero(numero);
        }
    }
}
