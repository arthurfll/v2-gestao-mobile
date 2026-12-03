namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

public sealed record ContaDeBloco(IReadOnlyList<LinhaDaConta> Linhas) : BlocoDaMemoria;
