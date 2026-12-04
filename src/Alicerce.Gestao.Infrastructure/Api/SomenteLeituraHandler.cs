using System.Net;
using System.Text;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Recusa no próprio app toda escrita quando ele está somente leitura. O acesso continua funcionando.</summary>
public sealed class SomenteLeituraHandler(OpcoesDaApi opcoes) : DelegatingHandler
{
    private const string Recusa =
        """{"detail":"O app está somente leitura: nada foi enviado. Para lançar ou alterar, use o site."}""";

    private static readonly string[] Permitidas = ["/api/auth/entrar", "/api/auth/sair"];

    private const string TrocaDeSenha = "/api/auth/senha";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        !opcoes.SomenteLeitura || request.Method == HttpMethod.Get || Permitida(request.RequestUri!.AbsolutePath)
            ? base.SendAsync(request, cancellationToken)
            : Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(Recusa, Encoding.UTF8, "application/json"),
            });

    private bool Permitida(string caminho) =>
        Permitidas.Contains(caminho) || (opcoes.PermiteTrocarSenha && caminho == TrocaDeSenha);
}
