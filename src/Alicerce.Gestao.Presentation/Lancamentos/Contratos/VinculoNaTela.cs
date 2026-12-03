using System.Windows.Input;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

/// <summary>Centro de custo ou cidade vinculado ao contrato.</summary>
/// <param name="Centro">Nulo quando é cidade.</param>
/// <param name="Remover">Nulo para quem não é o Super Admin.</param>
public sealed record VinculoNaTela(string Nome, CentroDeCusto? Centro, ICommand? Remover)
{
    public bool PodeRemover => Remover is not null;

    public string DescricaoDeRemover => Centro is null ? $"Remover {Nome}" : $"Desvincular {Nome}";
}
