using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Presentation.Tests;

internal sealed class PainelSemNumeros : ILeitorDoPainelInicial
{
    public Task<Resultado<PainelInicial>> ObterAsync(CancellationToken cancelamento) =>
        Task.FromResult(Resultado<PainelInicial>.Erro(TipoDeFalha.SemConexao, "Falha de conexão. Tente de novo."));
}
