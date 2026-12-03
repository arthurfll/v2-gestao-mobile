using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Um contrato (ou, no fim, o limite bancário), com as colunas da tabela da web.</summary>
public sealed record ItemDeContrato(
    string Credor, string Contrato, string Tipo, string Parcela, string Pagas, string Taxa, string SaldoDevedor,
    string APagar, string Proxima)
{
    public bool ComVencidas { get; init; }

    public bool EhLimite { get; init; }

    public bool LimiteNoFim { get; init; }

    public ICommand? Abrir { get; init; }

    public string Condicoes => $"{Tipo} · parcela {Parcela} · pagas {Pagas} · taxa {Taxa}";

    public string Valores => $"Saldo devedor est. {SaldoDevedor}";

    public string Descricao => $"{Credor}: {Contrato}. {Condicoes}. {Valores}. A pagar {APagar}. {Proxima}";
}
