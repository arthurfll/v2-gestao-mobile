namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Medição com os serviços do SIGSOP ainda sendo lançados.</summary>
public sealed record ComposicaoPendente(int Id, string Obra, int? Bm, DateOnly Competencia, decimal Valor);
