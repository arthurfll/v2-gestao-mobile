using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Listas dos formulários (<c>GET /api/medicoes/apoio</c>).</summary>
public sealed record ApoioDeMedicoes(
    IReadOnlyList<ObraCadastrada> Obras, IReadOnlyList<StatusDeMedicao> Status, IReadOnlyList<TipoDeServico> TiposDeServico,
    IReadOnlyList<ContratoDeApoio> Contratos, bool PodeEditar, bool PodeEditarObras, bool PodeConferir);
