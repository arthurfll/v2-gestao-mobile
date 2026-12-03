namespace Alicerce.Gestao.Domain.Contratos.AReceber;

public sealed record ProcessoPago(IReadOnlyList<ReajustePago> Itens)
{
    public string Obra => Itens[0].Obra;

    public string Contrato => Itens[0].Contrato;

    public string? Protocolo => string.IsNullOrEmpty(Itens[0].Protocolo) ? null : Itens[0].Protocolo;

    public decimal Valor => Itens.Sum(i => i.Liquido);
}
