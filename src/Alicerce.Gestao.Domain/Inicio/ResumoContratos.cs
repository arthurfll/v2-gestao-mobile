namespace Alicerce.Gestao.Domain.Inicio;

public sealed record ResumoContratos(decimal AReceber, string Alerta, IReadOnlyList<ValorDaEtapa> Etapas);
