namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>Resposta de <c>/api/atualizacao</c> (backend/app/rotas/atualizacao.py).</summary>
/// <param name="Pode">Só o perfil ADMIN pode pedir; quem diz é o servidor.</param>
public sealed record EstadoDaAtualizacao(DateTimeOffset? DadosEm, bool Pode, PedidoDeAtualizacao? Ultima);
