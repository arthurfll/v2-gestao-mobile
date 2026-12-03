using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Linha da lista: o cabeçalho de um dia (com o total) ou um título.</summary>
public sealed record ItemDaAgenda(bool EhDia, string Cabecalho, string Valor)
{
    public bool EhTitulo => !EhDia;

    public bool Vencido { get; init; }

    public string Credor { get; init; } = string.Empty;

    public string Origem { get; init; } = string.Empty;

    public string Historico { get; init; } = string.Empty;

    public string Parcial { get; init; } = string.Empty;

    public bool EhParcial => Parcial.Length > 0;

    public ICommand? Abrir { get; init; }

    public string Descricao => (Vencido ? "Vencido. " : string.Empty) + $"{Cabecalho}, {Credor}, {Valor} {Parcial}".TrimEnd();
}
