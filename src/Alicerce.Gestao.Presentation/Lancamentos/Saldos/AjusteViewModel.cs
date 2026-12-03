using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public sealed class AjusteViewModel : ObservableObject
{
    private readonly Action _alterado;
    private string _descricao;
    private string _valor;

    public AjusteViewModel(
        int? id, string descricao, string valor, bool somenteLeitura, bool podeRemover, Action alterado,
        Action<AjusteViewModel> remover)
    {
        (Id, SomenteLeitura, PodeRemover, _alterado) = (id, somenteLeitura, podeRemover, alterado);
        (_descricao, _valor) = (descricao, valor);
        Remover = new RelayCommand(() => remover(this));
    }

    public int? Id { get; }

    public bool SomenteLeitura { get; }

    public bool PodeRemover { get; }

    public ICommand Remover { get; }

    public string Descricao
    {
        get => _descricao;
        set
        {
            if (SetProperty(ref _descricao, value ?? string.Empty))
            {
                _alterado();
            }
        }
    }

    public string Valor
    {
        get => _valor;
        set
        {
            if (SetProperty(ref _valor, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(ValorInvalido));
                _alterado();
            }
        }
    }

    public decimal? Numero => LeitorDeNumero.Ler(Valor);

    public bool ValorInvalido => Numero is null;

    public bool Invalido => ValorInvalido || string.IsNullOrWhiteSpace(Descricao);
}
