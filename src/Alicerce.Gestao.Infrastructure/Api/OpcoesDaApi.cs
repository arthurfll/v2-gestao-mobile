namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Endereço e identificação do app perante a API.</summary>
public sealed record OpcoesDaApi
{
    // Endereços do próprio aparelho ou da máquina de desenvolvimento (10.0.2.2 no emulador Android).
    private static readonly string[] HostsLocais = ["localhost", "127.0.0.1", "10.0.2.2"];

    public OpcoesDaApi(Uri endereco, string agente, bool permitirHttpLocal, bool testeEmDebug = false)
    {
        var local = HostsLocais.Contains(endereco.Host);
        var httpLocal = permitirHttpLocal && endereco.Scheme == Uri.UriSchemeHttp && local;
        if (endereco.Scheme != Uri.UriSchemeHttps && !httpLocal)
        {
            throw new ArgumentException("A API exige HTTPS.", nameof(endereco));
        }

        Endereco = endereco;
        Agente = agente;
        SomenteLeitura = testeEmDebug && !local;
    }

    public Uri Endereco { get; }

    public string Agente { get; }

    /// <summary>
    /// Build de teste apontado para fora da máquina de desenvolvimento: nenhuma escrita sai do app
    /// (AGENTS.md, seção 11: nunca testar escritas contra produção).
    /// </summary>
    public bool SomenteLeitura { get; }
}
