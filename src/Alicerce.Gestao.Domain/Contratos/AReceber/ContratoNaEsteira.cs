namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>O a receber de um contrato (só medições), por onde está.</summary>
public sealed record ContratoNaEsteira(ContratoAReceber Contrato, decimal NaEmpresa, decimal NoOrgao)
{
    public decimal Total => NaEmpresa + NoOrgao;
}
