using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Infrastructure.Inicio;

/// <summary>Usado com a API enquanto o cálculo das portas não é portado: as portas ficam sem números.</summary>
public sealed class PainelInicialNaoIntegrado : ILeitorDoPainelInicial
{
    public Task<Resultado<PainelInicial>> ObterAsync(CancellationToken cancelamento) =>
        Task.FromResult(Resultado<PainelInicial>.Erro(
            TipoDeFalha.Servidor, "Os números do Início ainda não foram integrados à API."));
}
