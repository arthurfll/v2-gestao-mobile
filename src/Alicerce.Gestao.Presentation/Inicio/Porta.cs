using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Inicio;

/// <summary>Um dos grandes cartões da página inicial (frontend/src/paginas/Inicio.tsx).</summary>
public sealed record Porta(string Numero, string Titulo, string Descricao, string RotuloDoValor, ICommand Abrir)
{
    public string? Foto { get; init; }

    public bool TemFoto => Foto is not null;

    public string Valor { get; init; } = "…";

    public string Aviso { get; init; } = "carregando…";

    public bool AvisoDeAtencao { get; init; }

    public IReadOnlyList<BarraDoMes> Meses { get; init; } = [];

    public bool TemGrafico => Meses.Count > 0;

    public string DescricaoDoGrafico { get; init; } = string.Empty;

    public IReadOnlyList<BarraDeEtapa> Etapas { get; init; } = [];

    public bool TemEtapas => Etapas.Count > 0;

    public IReadOnlyList<Atalho> Atalhos { get; init; } = [];

    public string RotuloDeAbrir => $"Abrir {Titulo}";
}
