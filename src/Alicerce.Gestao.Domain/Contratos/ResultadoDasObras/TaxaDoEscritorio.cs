namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="Escritorio">Custo do escritório e da Matriz, sem guias de imposto e sem retirada de sócios.</param>
/// <param name="Taxa">Escritório sobre a receita de todas as obras.</param>
/// <param name="Receita">Receita de todas as obras.</param>
public sealed record TaxaDoEscritorio(decimal Escritorio, decimal Taxa, decimal Receita)
{
    /// <summary>A parte do escritório que cabe às obras consideradas, proporcional à receita delas.</summary>
    public decimal ParteDe(decimal receitaDasObras) => Receita > 0 ? Escritorio * (receitaDasObras / Receita) : 0;
}
