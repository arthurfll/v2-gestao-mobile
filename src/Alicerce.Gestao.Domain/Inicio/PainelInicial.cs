namespace Alicerce.Gestao.Domain.Inicio;

/// <summary>Os números das três portas da página inicial. Parte nula: não foi buscada para este perfil.</summary>
public sealed record PainelInicial(
    DateOnly Hoje,
    ParteDoPainel<ResumoFinanceiro>? Financeiro,
    ParteDoPainel<ResumoContratos>? Contratos,
    ParteDoPainel<ResumoCompras>? Compras);
