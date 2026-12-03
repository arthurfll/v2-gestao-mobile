namespace Alicerce.Gestao.Domain.Inicio;

/// <summary>Os números das três portas da página inicial.</summary>
public sealed record PainelInicial(
    DateOnly Hoje, ResumoFinanceiro Financeiro, ResumoContratos Contratos, ResumoCompras Compras);
