namespace Alicerce.Gestao.Domain.Contratos.Painel;

public sealed record ObraDoContrato(int Id, int Contrato, string Nome, string? Codigo, string Orgao, bool Ativa)
{
    /// <summary>Órgão que não é a SOP: a prefeitura.</summary>
    public const string Prefeitura = "OUTRO";

    public const string SopRodovias = "RODOVIAS";
}
