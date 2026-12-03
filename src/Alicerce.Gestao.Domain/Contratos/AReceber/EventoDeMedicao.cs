using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.AReceber;

public sealed record EventoDeMedicao(
    DateTime Quando, int Medicao, string Obra, int? Bm, TipoDeMedicao Tipo, string Autor, IReadOnlyList<Mudanca> Mudancas);
