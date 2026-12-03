using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TextoDeAnalise = Alicerce.Gestao.Domain.Comum.Texto;

namespace Alicerce.Gestao.Presentation.Lancamentos.Estoques;

public sealed partial class ObraViewModel : ObservableObject
{
    private readonly Action _alterado;
    private string _texto;
    private string _observacao;

    public ObraViewModel(ObraNoEstoque obra, bool somenteLeitura, Action alterado)
    {
        (Obra, SomenteLeitura, _alterado) = (obra, somenteLeitura, alterado);
        _texto = obra.Valor is { } v ? Formato.Numero(v) : string.Empty;
        _observacao = obra.Observacao ?? string.Empty;
    }

    public ObraNoEstoque Obra { get; }

    public bool SomenteLeitura { get; }

    public string Nome => Obra.Obra + (Obra.Ativa ? string.Empty : " (inativa)");

    public string UltimoLancamento => Obra is { Anterior: { } a, MesAnterior: { } m }
        ? $"Último lançamento: {Formato.Reais(a)} ({TextoDeAnalise.Mes(m)})"
        : "Último lançamento: —";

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

    public string Observacao
    {
        get => _observacao;
        set
        {
            if (SetProperty(ref _observacao, value ?? string.Empty))
            {
                _alterado();
            }
        }
    }

    public ValorDigitado Valor => ValorDigitado.De(Texto);

    [ObservableProperty]
    public partial bool Invalido { get; set; }

    [ObservableProperty]
    public partial bool Mudou { get; set; }

    [ObservableProperty]
    public partial bool Subiu { get; set; }

    [ObservableProperty]
    public partial bool Caiu { get; set; }

    /// <summary>Calculada sozinha: estoque digitado − último lançamento.</summary>
    [ObservableProperty]
    public partial string Variacao { get; set; } = string.Empty;

    public void Recalcular()
    {
        var valor = Valor;
        Invalido = valor.Invalido;
        decimal? diferenca = !valor.EmBranco && !valor.Invalido && Obra.Anterior is { } a ? valor.Numero - a : null;
        Mudou = diferenca is { } d and not 0;
        Subiu = diferenca > 0.005m;
        Caiu = diferenca < -0.005m;
        Variacao = "Variação: " + diferenca switch
        {
            null => "—",
            { } x when Math.Abs(x) < 0.005m => "igual",
            { } x => (x > 0 ? "+" : "−") + Formato.Reais(Math.Abs(x)),
        };
    }

    [RelayCommand]
    private void Formatar()
    {
        if (!SomenteLeitura)
        {
            Texto = ValorDigitado.AoSairDoCampo(Texto);
        }
    }
}
