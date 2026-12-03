using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Líquido, pendente e faixa como a rota de lista calcula; só para o modo simulado.</summary>
public static class SituacaoSimulada
{
    public static (decimal Liquido, decimal Pendente, FaixaAReceber? Faixa) Calcular(
        decimal valor, decimal participacao, decimal? retencao, decimal? empenhoPago, decimal? recebidoErp, bool notaPaga,
        TipoDeMedicao tipo, bool protocolada)
    {
        var liquido = Math.Round((valor * participacao / 100) - (retencao ?? 0), 2, MidpointRounding.AwayFromZero);
        var doEmpenho = valor == 0 ? 0 : liquido * (empenhoPago ?? 0) / valor;
        var pendente = notaPaga
            ? 0
            : Math.Round(Math.Max(0, liquido - Math.Max(doEmpenho, recebidoErp ?? 0)), 2, MidpointRounding.AwayFromZero);
        if (pendente <= 1)
        {
            pendente = 0;
        }

        FaixaAReceber? faixa = pendente == 0 ? null
            : tipo == TipoDeMedicao.Reajuste ? FaixaAReceber.Reajuste
            : protocolada ? FaixaAReceber.Ate30 : FaixaAReceber.Ate60;
        return (liquido, pendente, faixa);
    }
}
