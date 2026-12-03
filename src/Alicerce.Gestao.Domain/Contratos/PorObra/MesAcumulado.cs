namespace Alicerce.Gestao.Domain.Contratos.PorObra;

/// <summary>Medido (bruto), recebido e retenção acumulados até o fim do mês.</summary>
public sealed record MesAcumulado(DateOnly Mes, decimal Medido, decimal Recebido, decimal Retencao)
{
    public decimal FaltaReceber => Math.Max(0, Medido - Recebido - Retencao);
}
