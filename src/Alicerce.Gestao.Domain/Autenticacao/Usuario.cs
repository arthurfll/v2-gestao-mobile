namespace Alicerce.Gestao.Domain.Autenticacao;

/// <summary>Estado do usuário autenticado, como o servidor o descreve. Nada aqui é deduzido no aparelho.</summary>
public sealed record Usuario(
    string Nome,
    string Email,
    string Perfil,
    bool Superadmin,
    EtapaLogin Etapa,
    EscopoObras Escopo,
    IReadOnlyDictionary<string, NivelAcesso> Permissoes)
{
    public const string PerfilAdministrador = "ADMIN";

    public bool Administrador => Perfil == PerfilAdministrador;

    public bool Pode(string tela, NivelAcesso nivel = NivelAcesso.Ver) =>
        Permissoes.GetValueOrDefault(tela, NivelAcesso.Nao) >= nivel;

    /// <summary>
    /// O que separa uma memória de leitura de outra (identidadeDe, frontend/src/api.ts):
    /// e-mail normalizado, perfil, superadmin, escopo e permissões.
    /// </summary>
    public string Identidade
    {
        get
        {
            var permissoes = string.Join(
                ',',
                Permissoes.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key}={p.Value}"));
            return $"{Email.Trim().ToLowerInvariant()}|{Perfil}|{(Superadmin ? 'S' : 'N')}|{Escopo}|{permissoes}";
        }
    }

    /// <summary>Muda quando qualquer coisa visível da sessão muda (impressaoDe, frontend/src/api.ts).</summary>
    public string Impressao => $"{Identidade}|{Nome}|{Etapa}";
}
