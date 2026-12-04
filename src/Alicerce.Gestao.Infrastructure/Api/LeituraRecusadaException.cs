using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Leva a falha através da memória de leitura, que não guarda o que termina em exceção.</summary>
internal sealed class LeituraRecusadaException(Falha falha) : Exception(falha.Mensagem)
{
    public Falha Falha { get; } = falha;
}
