using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Corpo de <c>POST</c>/<c>PUT /api/contratos</c>.</summary>
public sealed record DadosDoContrato(
    int? Num, string? NumeroOficial, string Nome, string? Contratante, OrgaoDaObra? Orgao, string? CodigoObraSop,
    decimal ValorOriginal, DateOnly? DataAssinatura, decimal? AliquotaImpostos, bool FaturaPropria, int? NumRobo,
    SituacaoDoContrato Situacao, string? Observacao);
