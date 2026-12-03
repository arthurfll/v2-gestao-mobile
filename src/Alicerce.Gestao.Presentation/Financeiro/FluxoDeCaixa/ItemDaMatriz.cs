using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Uma linha da matriz com o valor da coluna escolhida.</summary>
public sealed record ItemDaMatriz(string Rotulo, string Valor, string Comparacao, int Nivel)
{
    public bool Forte { get; init; }

    public bool Calculada { get; init; }

    public bool Negativa { get; init; }

    public bool Ruim { get; init; }

    public bool Aberta { get; init; }

    public bool PodeAbrir { get; init; }

    /// <summary>A linha "+ N beneficiários…".</summary>
    public bool EhMais { get; init; }

    public bool EhLinha => !EhMais;

    public string Seta => Aberta ? "▾" : "▸";

    /// <summary>Recuo por nível, em unidades de desenho.</summary>
    public double Recuo => (Nivel - 1) * 14;

    public ICommand? Alternar { get; init; }

    public ICommand? Abrir { get; init; }

    public string Descricao => $"{Rotulo}: {Valor}. {Comparacao}";

    public string DescricaoDaSeta => (Aberta ? "Fechar " : "Abrir ") + Rotulo;
}
