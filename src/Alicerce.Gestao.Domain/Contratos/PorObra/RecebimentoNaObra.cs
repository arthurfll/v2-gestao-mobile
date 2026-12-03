using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.PorObra;

public sealed record RecebimentoNaObra(RecebimentoDaMedicao Recebimento, MedicaoAnalisada Medicao);
