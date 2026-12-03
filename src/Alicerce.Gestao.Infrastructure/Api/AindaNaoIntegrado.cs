using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>
/// Resposta das telas já portadas cuja leitura da API ainda não existe: primeiro tudo funciona no modo
/// simulado, depois vem a integração (AGENTS.md, seção 15).
/// </summary>
internal static class AindaNaoIntegrado
{
    public static Task<Resultado<T>> Resposta<T>() => Task.FromResult(Resultado<T>.Erro(
        TipoDeFalha.Servidor, "Esta tela ainda não foi integrada à API."));
}
