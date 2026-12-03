using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;

namespace Alicerce.Gestao.Application.Contratos.AReceber;

/// <summary>O que o ERP tem sobre uma medição: notas fiscais e recebimentos.</summary>
public interface ILeitorDeDocumentosDaMedicao
{
    Task<Resultado<IReadOnlyList<NotaFiscalDaMedicao>>> NotasAsync(int medicao, CancellationToken cancelamento);

    Task<Resultado<IReadOnlyList<RecebimentoNoErp>>> RecebimentosAsync(int medicao, CancellationToken cancelamento);
}
