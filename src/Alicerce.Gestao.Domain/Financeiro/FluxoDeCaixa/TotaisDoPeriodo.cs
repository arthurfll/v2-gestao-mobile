namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <param name="RecebimentoDeObras">Parte das entradas que é medição recebida.</param>
/// <param name="Operacionais">Saídas operacionais.</param>
/// <param name="Captacao">Empréstimos e financiamentos que entraram.</param>
public sealed record TotaisDoPeriodo(
    decimal Entradas, decimal Saidas, decimal RecebimentoDeObras, decimal Operacionais, decimal Captacao)
{
    public decimal Resultado => Entradas - Saidas;

    /// <summary>Recebimentos de obras menos as saídas operacionais (sem dívida, investimentos e retirada de sócios).</summary>
    public decimal GeracaoOperacional => RecebimentoDeObras - Operacionais;
}
