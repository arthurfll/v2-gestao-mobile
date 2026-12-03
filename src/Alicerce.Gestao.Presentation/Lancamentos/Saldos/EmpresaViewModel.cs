using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public sealed partial class EmpresaViewModel(string empresa, IReadOnlyList<ContaViewModel> contas) : ObservableObject
{
    public string Titulo => empresa == "Alicerce" ? "Construtora Alicerce" : empresa;

    public string Quantidade => $"{contas.Count} contas";

    public IReadOnlyList<ContaViewModel> Contas => contas;

    [ObservableProperty]
    public partial IReadOnlyList<LinhaDeTotal> Totais { get; set; } = [];

    [ObservableProperty]
    public partial string SaldoComLimite { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool Negativo { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SetaDoTotal))]
    public partial bool TotalAberto { get; set; }

    public string SetaDoTotal => TotalAberto ? "▾" : "▸";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErros))]
    public partial string Erros { get; set; } = string.Empty;

    public bool TemErros => Erros.Length > 0;

    public bool Recalcular()
    {
        Erros = string.Join('\n', Contas.SelectMany(c => c.Recalcular()).ToList());

        var total = ValoresDeSaldo.Somar(Contas.Select(c => c.Valores));
        Totais =
        [
            .. Enum.GetValues<CampoDeSaldo>().Select(c => new LinhaDeTotal(Rotulos.De(c), Formato.Reais(total[c]), total[c] < 0)),
            new("Limite total", Formato.Reais(total.LimiteTotal), false),
            new("Limite utilizado", Formato.Reais(total.LimiteUtilizado), false),
        ];
        SaldoComLimite = Formato.Reais(total.SaldoComLimite);
        Negativo = total.SaldoComLimite < 0;
        return Contas.Any(c => c.ComErro);
    }

    [RelayCommand]
    private void AlternarTotal() => TotalAberto = !TotalAberto;
}
