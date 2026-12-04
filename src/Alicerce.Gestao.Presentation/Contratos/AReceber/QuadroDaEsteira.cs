using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <param name="Grupo">"Na empresa · ainda sem protocolo", acima do primeiro quadro de cada grupo; vazio nos demais.</param>
/// <param name="Pagos">A linha dos reajustes pagos; vazia nos quadros de medição.</param>
public sealed record QuadroDaEsteira(
    string Grupo, string Nome, string Valor, string Quantidade, IReadOnlyList<SecaoDaEsteira> Secoes,
    string Pagos = "", ICommand? AbrirPagos = null)
{
    public bool TemGrupo => Grupo.Length > 0;

    public bool TemPagos => Pagos.Length > 0;

    public bool TemListaDePagos => AbrirPagos is not null;

    public bool SemListaDePagos => TemPagos && !TemListaDePagos;
}
