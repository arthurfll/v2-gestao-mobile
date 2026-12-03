namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

public sealed record ListaDeContratos(IReadOnlyList<ResumoDeContrato> Contratos, bool PodeEditar);
