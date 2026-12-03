namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

public sealed record ContaNaMemoria(IReadOnlyList<LinhaDaConta> Linhas) : ItemDaMemoria;
