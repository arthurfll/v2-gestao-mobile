namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <summary>Centro de custo do ERP ligado a um contrato ou a uma obra.</summary>
/// <param name="Dono">Id do contrato ou da obra, conforme a lista.</param>
public sealed record CentroLigado(int Dono, int Sk, string Nome, string Origem, string? G90, string? Informakon);
