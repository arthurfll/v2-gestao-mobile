using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Autenticacao;

public sealed class AutenticacaoApi(ClienteApi api) : IAutenticacao
{
    private static JsonDeAutenticacao Json => JsonDeAutenticacao.Default;

    public async Task<Resultado<Usuario>> EntrarAsync(string email, string senha, CancellationToken cancelamento) =>
        Mapear(await api.EscreverAsync(
            HttpMethod.Post, "/api/auth/entrar", new EntradaDto(email, senha), Json.EntradaDto, Json.EstadoLoginDto,
            cancelamento));

    public async Task<Resultado<Usuario>> ObterUsuarioAsync(CancellationToken cancelamento) =>
        Mapear(await api.ObterAsync("/api/auth/eu", Json.EstadoLoginDto, cancelamento));

    public async Task<Resultado<Usuario>> TrocarSenhaAsync(string atual, string nova, CancellationToken cancelamento) =>
        Mapear(await api.EscreverAsync(
            HttpMethod.Post, "/api/auth/senha", new TrocaSenhaDto(atual, nova), Json.TrocaSenhaDto, Json.EstadoLoginDto,
            cancelamento));

    /// <summary>A falha é irrelevante: o aparelho esquece a sessão de qualquer forma (caso de uso Sair).</summary>
    public async Task SairAsync(CancellationToken cancelamento) =>
        await api.EscreverAsync(
            HttpMethod.Post, "/api/auth/sair", new CorpoVazioDto(), Json.CorpoVazioDto, Json.SaidaDto, cancelamento);

    private static Resultado<Usuario> Mapear(Resultado<EstadoLoginDto> resposta)
    {
        if (!resposta.Sucesso)
        {
            return Resultado<Usuario>.Erro(resposta.Falha!);
        }

        var dto = resposta.Valor;
        var permissoes = (dto.Permissoes ?? []).ToDictionary(p => p.Key, p => Nivel(p.Value), StringComparer.Ordinal);
        return Resultado<Usuario>.Ok(new Usuario(
            dto.Nome,
            dto.Email,
            dto.Perfil,
            dto.Superadmin,
            // Etapa desconhecida nunca libera o app.
            dto.Etapa == "ok" ? EtapaLogin.Ok : EtapaLogin.TrocarSenha,
            dto.Escopo == "LISTA" ? EscopoObras.Lista : EscopoObras.Todas,
            permissoes));
    }

    private static NivelAcesso Nivel(string texto) => texto switch
    {
        "LANCAR" => NivelAcesso.Lancar,
        "VER" => NivelAcesso.Ver,
        _ => NivelAcesso.Nao,
    };
}
