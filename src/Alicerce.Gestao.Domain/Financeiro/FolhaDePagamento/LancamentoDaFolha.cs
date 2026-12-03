namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record LancamentoDaFolha(
    DateOnly Data, string Categoria, string Local, string Centro, string Fornecedor, decimal Valor, string Historico,
    string Erp);
