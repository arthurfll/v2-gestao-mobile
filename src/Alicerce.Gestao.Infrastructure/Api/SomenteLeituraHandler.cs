using System.Net;
using System.Text;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Recusa no próprio app toda escrita de um build somente leitura. Entrar e sair continuam.</summary>
public sealed class SomenteLeituraHandler(OpcoesDaApi opcoes) : DelegatingHandler
{
    private const string Recusa =
        """{"detail":"Teste contra o servidor real: o app está somente leitura e nada foi enviado."}""";

    private static readonly string[] Permitidas = ["/api/auth/entrar", "/api/auth/sair"];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        !opcoes.SomenteLeitura || request.Method == HttpMethod.Get || Permitidas.Contains(request.RequestUri!.AbsolutePath)
            ? base.SendAsync(request, cancellationToken)
            : Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(Recusa, Encoding.UTF8, "application/json"),
            });
}
