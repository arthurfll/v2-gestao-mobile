using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Nomes dos tokens de Resources/Styles/FluxoDeCaixa.xaml.</summary>
public static class CoresDoFluxo
{
    public const string Igual = "FlxIgual";
    public const string EntrouMais = "FlxEntrouMais";
    public const string SaiuMais = "FlxSaiuMais";
    public const string AnoAtual = "FlxAnoAtual";
    public const string AnoAnterior = "FlxAnoAnterior";

    public static string Do(BlocoDeSaida bloco) => bloco switch
    {
        BlocoDeSaida.Operacional => "FlxOperacional",
        BlocoDeSaida.Investimento => "FlxInvestimento",
        BlocoDeSaida.Divida => "FlxDivida",
        _ => "FlxSocios",
    };
}
