namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Prévia calculada pelo servidor (backend/app/retencao.py). O app só mostra.</summary>
public sealed record CalculoDeRetencao(
    decimal? BaseInss, decimal? Iss, decimal? Inss, decimal? Ir, decimal? Retencao, IReadOnlyList<string> Erros);
