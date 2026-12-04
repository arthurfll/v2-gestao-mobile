namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Contrato que não está em execução, ou centro de obra sem contrato.</summary>
/// <param name="RecebidoSemMedicao">Na Econômica: recebeu, mas não tem medição na base.</param>
public sealed record OutraObra(int? Contrato, string Nome, string Situacao, decimal Receita, decimal Custo, decimal RecebidoSemMedicao);
