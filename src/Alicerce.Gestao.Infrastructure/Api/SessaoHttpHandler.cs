using System.Net;
using Alicerce.Gestao.Application.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>
/// Cuida do cookie de sessão (o handler de rede deve estar com cookies automáticos desligados), dos
/// cabeçalhos exigidos pela API e da sessão recusada. Não envia Origin.
/// </summary>
public sealed class SessaoHttpHandler(
    IArmazenamentoDeToken armazenamento, IExpiracaoDeSessao expiracao, IAcessoRecusado acesso, OpcoesDaApi opcoes)
    : DelegatingHandler
{
    private const string Cookie = "gestao_sid";

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var destino = request.RequestUri!;
        if (destino.Scheme != opcoes.Endereco.Scheme || destino.Authority != opcoes.Endereco.Authority)
        {
            throw new InvalidOperationException("O token de sessão só vai para o endereço da API.");
        }

        var token = await armazenamento.ObterAsync();
        if (token is not null)
        {
            request.Headers.Add("Cookie", $"{Cookie}={token}");
        }

        if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
        {
            request.Headers.Add("X-Gestao", "1");
        }

        request.Headers.TryAddWithoutValidation("User-Agent", opcoes.Agente);

        var resposta = await base.SendAsync(request, cancellationToken);
        await GuardarCookieAsync(resposta);

        var rotaDeAcesso = destino.AbsolutePath.StartsWith("/api/auth/", StringComparison.Ordinal);
        // Um 401 atrasado, do token anterior, não derruba um login feito enquanto ele vinha.
        if (resposta.StatusCode == HttpStatusCode.Unauthorized && !rotaDeAcesso && await armazenamento.ObterAsync() == token)
        {
            await armazenamento.ApagarAsync();
            expiracao.Expirar();
        }
        else if (resposta.StatusCode == HttpStatusCode.Forbidden && !rotaDeAcesso)
        {
            acesso.Recusar();
        }

        return resposta;
    }

    private async Task GuardarCookieAsync(HttpResponseMessage resposta)
    {
        if (!resposta.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            return;
        }

        foreach (var cookie in cookies)
        {
            var par = cookie.Split(';')[0];
            if (!par.StartsWith(Cookie + "=", StringComparison.Ordinal))
            {
                continue;
            }

            // A validade é controlada pelo servidor (a sessão é renovada pelo uso): max-age é ignorado.
            var valor = par[(Cookie.Length + 1)..].Trim('"');
            if (valor.Length == 0)
            {
                await armazenamento.ApagarAsync();
            }
            else
            {
                await armazenamento.GravarAsync(valor);
            }
        }
    }
}
