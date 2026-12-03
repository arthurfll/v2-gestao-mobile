namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

public sealed record EncargosDoMes(DateOnly Mes, decimal Inss, decimal Fgts, decimal? SobreSalario, bool InssBaixo);
