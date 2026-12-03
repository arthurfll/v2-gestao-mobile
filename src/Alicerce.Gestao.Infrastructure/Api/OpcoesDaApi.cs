namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Endereço e identificação do app perante a API.</summary>
public sealed record OpcoesDaApi
{
    // Endereços do próprio aparelho ou da máquina de desenvolvimento (10.0.2.2 no emulador Android).
    private static readonly string[] HostsLocais = ["localhost", "127.0.0.1", "10.0.2.2"];

    public OpcoesDaApi(Uri endereco, string agente, bool permitirHttpLocal)
    {
        var httpLocal = permitirHttpLocal && endereco.Scheme == Uri.UriSchemeHttp && HostsLocais.Contains(endereco.Host);
        if (endereco.Scheme != Uri.UriSchemeHttps && !httpLocal)
        {
            throw new ArgumentException("A API exige HTTPS.", nameof(endereco));
        }

        Endereco = endereco;
        Agente = agente;
    }

    public Uri Endereco { get; }

    public string Agente { get; }
}
