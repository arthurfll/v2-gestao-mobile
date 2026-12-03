using System.Windows.Input;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

public sealed record SugestaoDeCentro(CentroDeCusto Centro, ICommand Vincular)
{
    public bool Livre => Centro.ContratoId is null or 0;

    public string Rotulo => $"{Centro.Nome} — {Centro.TextoErp}" + (string.IsNullOrEmpty(Centro.Contrato) ? string.Empty : $" · já em \"{Centro.Contrato}\"");
}
