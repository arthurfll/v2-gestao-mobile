namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Quanto a obra deve (em aberto, sem dívida bancária) e quanto tem a receber.</summary>
public sealed record CoberturaDaObra(ObraAReceber Obra, decimal Deve, decimal Vencido)
{
    public decimal Cobertura => Obra.AReceber / Deve;
}
