namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <param name="Base">Percentual do valor do serviço que entra na base do INSS.</param>
public sealed record TipoDeServico(int Id, string Descricao, decimal Base);
