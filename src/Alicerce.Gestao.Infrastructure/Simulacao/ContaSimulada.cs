using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Conta fictícia do modo simulado (docs/adr/0005).</summary>
public sealed record ContaSimulada(Usuario Usuario, string Descricao);
