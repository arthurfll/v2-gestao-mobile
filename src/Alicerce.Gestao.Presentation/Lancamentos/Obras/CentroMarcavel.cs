using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Lancamentos.Obras;

/// <summary>Um centro na lista de marcação do formulário.</summary>
public sealed class CentroMarcavel(CentroDeCusto centro, bool marcado, bool travado, bool principal, Action<CentroDeCusto> alternar)
    : ObservableObject
{
    public string Nome => centro.Nome;

    public string Erp => centro.TextoErp + (centro.ContratoId is > 0 ? string.Empty : " · ainda sem contrato")
        + (principal ? " · principal" : string.Empty) + (travado ? " · só o Super Admin remove" : string.Empty);

    public bool Liberado => !travado;

    public bool Marcado
    {
        get => marcado;
        set
        {
            if (value != marcado && !travado)
            {
                marcado = value;
                alternar(centro);
            }
        }
    }
}
