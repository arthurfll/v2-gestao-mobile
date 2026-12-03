namespace Alicerce.Gestao.Domain.Contratos.AReceber;

public sealed record ContratoAReceber(int Id, string Nome, decimal? ValorAtualizado, decimal MedidoBruto, decimal Medido, decimal Recebido);
