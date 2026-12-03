namespace Alicerce.Gestao.Presentation.Lancamentos.Estoques;

public sealed record ContratoNoEstoque(string Nome, string Quantidade, IReadOnlyList<ObraViewModel> Obras);
