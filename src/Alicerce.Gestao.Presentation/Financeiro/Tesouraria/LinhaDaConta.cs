namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

public sealed record LinhaDaConta(string Rotulo, string Valor, bool Total = false);
