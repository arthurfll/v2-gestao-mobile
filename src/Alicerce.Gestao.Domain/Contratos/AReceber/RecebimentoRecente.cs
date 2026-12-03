using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.AReceber;

public sealed record RecebimentoRecente(
    DateOnly Data, decimal Valor, string Fonte, string Base, int Medicao, string Obra, int? Bm, TipoDeMedicao Tipo);
