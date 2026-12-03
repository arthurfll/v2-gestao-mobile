namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record MedidoMensal(DateOnly Mes, string Contrato, decimal Valor);
