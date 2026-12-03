namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>O que o usuário escolheu na tela; sobrevive à atualização dos dados.</summary>
public sealed record EstadoDoFluxo
{
    /// <summary>Nulo é "todos os anos".</summary>
    public int? Ano { get; init; }

    public PeriodoEscolhido Periodo { get; init; } = PeriodoEscolhido.AnoAteHoje;

    /// <summary>Nulo (todas), um nome ou um recorte de <see cref="Obras"/>.</summary>
    public string? Obra { get; init; }

    public string? Tipo { get; init; }

    public string? Grupo { get; init; }

    public string? Beneficiario { get; init; }

    public string? Erp { get; init; }

    public ModoDaMatriz Modo { get; init; } = ModoDaMatriz.Natureza;

    /// <summary>Níveis abertos de uma vez (1 a 4).</summary>
    public int Nivel { get; init; } = 1;

    /// <summary>Linhas abertas à mão; "+" no fim mostra todos os beneficiários da linha.</summary>
    public IReadOnlySet<string> Abertas { get; init; } = new HashSet<string>();

    public bool CompararAnoAnterior { get; init; }

    public bool AcumuladoOperacional { get; init; }

    /// <summary>Um mês só, aberto por semana (08/10/2026): primeiro dia do mês. Não muda os gráficos.</summary>
    public DateOnly? MesDetalhado { get; init; }

    public bool FiltroDeDespesa => Tipo is not null || Grupo is not null || Beneficiario is not null;

    public static EstadoDoFluxo Inicial(DateOnly hoje) => new() { Ano = hoje.Year };
}
