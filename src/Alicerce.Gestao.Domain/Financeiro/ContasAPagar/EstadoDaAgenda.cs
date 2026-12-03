namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>O que o usuário escolheu na Agenda; sobrevive à atualização dos dados.</summary>
public sealed record EstadoDaAgenda
{
    public string Periodo { get; init; } = Periodos.TrintaDias;

    public DateOnly? De { get; init; }

    public DateOnly? Ate { get; init; }

    /// <summary>Contas de sábado e domingo contam no próximo dia útil.</summary>
    public bool DiaUtil { get; init; } = true;

    public FiltrosDaAgenda Filtros { get; init; } = new();

    /// <summary>Faixa de valor escolhida: nula (todos), uma pronta ou "livre". É explícita porque "todos" e "livre
    /// sem limites" têm os mesmos números (18/10/2026).</summary>
    public string? FaixaDeValor { get; init; }

    public DiaSelecionado? Dia { get; init; }

    /// <summary>"Para onde vai": p (prioridade), g (grupo), f (credor), c (obra) ou r (deve × receber).</summary>
    public string Dimensao { get; init; } = "p";

    public Ordenacao Ordem { get; init; } = new("d", 1);
}
