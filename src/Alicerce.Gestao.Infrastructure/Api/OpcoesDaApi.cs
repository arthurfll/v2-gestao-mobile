namespace Alicerce.Gestao.Infrastructure.Api;

/// <summary>Endereço e identificação do app perante a API.</summary>
public sealed record OpcoesDaApi
{
    // Endereços do próprio aparelho ou da máquina de desenvolvimento (10.0.2.2 no emulador Android).
    private static readonly string[] HostsLocais = ["localhost", "127.0.0.1", "10.0.2.2"];

    public OpcoesDaApi(
        Uri endereco, string agente, bool permitirHttpLocal, bool testeEmDebug = false, bool somenteLeitura = false)
    {
        var local = HostsLocais.Contains(endereco.Host);
        var httpLocal = permitirHttpLocal && endereco.Scheme == Uri.UriSchemeHttp && local;
        if (endereco.Scheme != Uri.UriSchemeHttps && !httpLocal)
        {
            throw new ArgumentException("A API exige HTTPS.", nameof(endereco));
        }

        Endereco = endereco;
        Agente = agente;
        var testeContraServidorReal = testeEmDebug && !local;
        SomenteLeitura = somenteLeitura || testeContraServidorReal;
        PermiteTrocarSenha = !testeContraServidorReal;
    }

    public Uri Endereco { get; }

    public string Agente { get; }

    /// <summary>
    /// Nenhuma escrita de negócio sai do app. Vale para o app publicado nesta primeira fase (docs/adr/0008) e,
    /// sempre, para o build de teste apontado para fora da máquina de desenvolvimento (AGENTS.md, seção 11).
    /// </summary>
    public bool SomenteLeitura { get; }

    /// <summary>
    /// A troca de senha é parte do acesso (senha provisória trava a entrada): só o build de teste contra o servidor
    /// real a recusa.
    /// </summary>
    public bool PermiteTrocarSenha { get; }
}
