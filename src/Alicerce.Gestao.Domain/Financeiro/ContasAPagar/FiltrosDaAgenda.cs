namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Filtros da barra. Nulo é "todos".</summary>
/// <param name="Grupo">Nome exibido do grupo.</param>
/// <param name="Credor">Chave do fornecedor (raiz do CNPJ).</param>
public sealed record FiltrosDaAgenda(
    string? Erp = null,
    string? Obra = null,
    string? Grupo = null,
    string? Subgrupo = null,
    string? Credor = null,
    string? Prioridade = null,
    string Busca = "",
    decimal? Minimo = null,
    decimal? Maximo = null)
{
    public bool Algum => Erp is not null || Obra is not null || Grupo is not null || Subgrupo is not null
        || Credor is not null || Prioridade is not null || Busca.Length > 0 || Minimo is not null || Maximo is not null;
}
