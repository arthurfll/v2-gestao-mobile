namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>
/// Cenários da auditoria de tesouraria (25/09/2026). Base é o padrão (decisão do Paulo). Origem:
/// <c>CENARIOS</c>, frontend/src/paginas/tesouraria/desenho.ts.
/// </summary>
public sealed record CenarioDeCaixa(string Chave, string Nome, Premissas Premissas)
{
    public static CenarioDeCaixa Otimista { get; } = new("otimista", "Otimista", new(6, 7.0m, PagamentoDeAtrasados.Nenhum, 4));

    public static CenarioDeCaixa Base { get; } = new("base", "Base", new(6, 5.5m, PagamentoDeAtrasados.MaisDeTrintaDias, 4));

    public static CenarioDeCaixa Pessimista { get; } = new("pessimista", "Pessimista", new(3, 4.0m, PagamentoDeAtrasados.Todos, 4));

    public static IReadOnlyList<CenarioDeCaixa> Todos { get; } = [Otimista, Base, Pessimista];
}
