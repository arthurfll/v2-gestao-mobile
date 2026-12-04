namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

public sealed record CompraDeFornecedor(int Sk, DateOnly Mes, string Fornecedor, string Grupo, decimal Valor);
