namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

/// <summary>Obra criada pelo robô SOP, esperando alguém conferir e salvar.</summary>
public sealed record ObraDoRobo(int Id, string Nome, string Codigo, string Conferir, string Contrato);
