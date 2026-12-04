using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

public sealed record DiaDeAtualizacoes(string Titulo, IReadOnlyList<ItemDeContratos> Itens);
