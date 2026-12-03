using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <summary>Quanto do valor da nota foi medido em um serviço da SOP.</summary>
public sealed class ServicoViewModel(TipoDeServico tipo, string texto, bool somenteLeitura, Action<int, string> alterado)
    : ObservableObject
{
    private string _texto = texto;

    public string Servico => tipo.Descricao;

    public string Base => $"Base INSS {Formato.Numero(tipo.Base)}%";

    public bool SomenteLeitura => somenteLeitura;

    public string Texto
    {
        get => _texto;
        set
        {
            if (SetProperty(ref _texto, value ?? string.Empty))
            {
                alterado(tipo.Id, _texto);
            }
        }
    }
}
