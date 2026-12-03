using System.Windows.Input;
using Alicerce.Gestao.Domain.Contratos.Carteira;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Contratos.Carteira;

public sealed partial class OpcaoDeSituacao(SituacaoDaCarteira situacao, string rotulo, ICommand escolher) : ObservableObject
{
    public SituacaoDaCarteira Situacao => situacao;

    public string Rotulo => rotulo;

    public ICommand Escolher => escolher;

    public string Descricao => Selecionada ? $"{rotulo}, selecionado" : rotulo;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Descricao))]
    public partial bool Selecionada { get; set; }
}
