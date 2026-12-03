namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Obra vista no SIGSOP sem cadastro no site.</summary>
public sealed record ObraSemCadastro(string Codigo, string Orgao, string? Descricao, IReadOnlyList<MedicaoDoSigsop> Medicoes);
