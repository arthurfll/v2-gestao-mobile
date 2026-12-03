namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Barra escolhida no gráfico: um dia, uma semana ou um mês.</summary>
public sealed record DiaSelecionado(DateOnly De, DateOnly Ate, string Rotulo);
