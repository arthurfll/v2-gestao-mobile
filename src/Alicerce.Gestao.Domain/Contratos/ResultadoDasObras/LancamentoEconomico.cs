namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Custo pela data da nota, já com a categoria do de-para do app de obra.</summary>
/// <param name="DoGrupo">Fornecedor do próprio grupo.</param>
/// <param name="ImpostoDaNota">Imposto pós-faturamento lançado nas notas (SUP.12.1203).</param>
public sealed record LancamentoEconomico(
    int Sk, DateOnly Mes, string Grupo, string Categoria, string TipoDeGasto, bool DoGrupo, bool Retirada, decimal Valor,
    bool ImpostoDaNota);
