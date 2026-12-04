namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <param name="FaturaPropria">A Alicerce emite a nota: há imposto pós-faturamento a estimar.</param>
/// <param name="ApareceNoPadrao">Definido em Administração › Filtros e regras; falso fica oculto até "Mostrar todas".</param>
public sealed record ContratoNoResultado(
    int Id,
    string Nome,
    string Situacao,
    string? Contratante,
    decimal ValorOriginal,
    decimal Aditivos,
    bool FaturaPropria,
    bool ApareceNoPadrao)
{
    public decimal Valor => ValorOriginal + Aditivos;

    public bool Ativo => Situacao == "ATIVA";
}
