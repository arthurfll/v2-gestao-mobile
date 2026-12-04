namespace Alicerce.Gestao.Infrastructure.Autenticacao;

/// <summary>Resposta de /api/auth (<c>_estado</c> em backend/app/rotas/auth.py).</summary>
internal sealed record EstadoLoginDto(
    string Etapa,
    string Nome,
    string Email,
    string Perfil,
    bool Superadmin,
    Dictionary<string, string>? Permissoes = null,
    string? Escopo = null);
