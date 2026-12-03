namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Uma semana do gráfico: realizada (à esquerda de hoje) ou projetada.</summary>
public sealed record SemanaNoGrafico(
    string Rotulo, decimal Entradas, decimal Saidas, bool Realizada, decimal? SaldoNoErp = null, decimal? SaldoNoCenario = null);
