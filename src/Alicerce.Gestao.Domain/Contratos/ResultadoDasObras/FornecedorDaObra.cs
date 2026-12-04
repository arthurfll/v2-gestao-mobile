namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="PrincipalGrupo">O grupo orçamentário com mais gasto no fornecedor.</param>
public sealed record FornecedorDaObra(string Nome, decimal Valor, string PrincipalGrupo);
