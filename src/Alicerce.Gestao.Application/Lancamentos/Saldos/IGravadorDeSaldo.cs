using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Application.Lancamentos.Saldos;

public interface IGravadorDeSaldo
{
    Task<Resultado<ResultadoDaGravacao>> SalvarDiaAsync(GravacaoDoDia dia, CancellationToken cancelamento);
}
