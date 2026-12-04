using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>Nomes dos tokens de cor do Resultado (Resources/Styles/Resultado.xaml e Colors.xaml).</summary>
public static class CoresDoResultado
{
    public const string Medido = "Ink";
    public const string Custo = "Serie2";
    public const string Positivo = "ContratoPositivo";
    public const string Critico = "ContratoCritico";
    public const string Entrada = "Ink2";
    public const string Fornecedor = "ContratoNoOrgao";
    public const string Poucas = "ContratoAtencao";
    public const string AlertaBg = "ResultadoAlertaBg";
    public const string Alerta = "ResultadoAlerta";
    public const string GraveBg = "ResultadoGraveBg";
    public const string Grave = "ResultadoGrave";
    public const string Informacao = "Selo";
    public const string TextoDeInformacao = "Ink2";

    /// <summary>Espaço sem cor, para a barra começar no meio.</summary>
    public const string Nada = "";

    public static string Da(string categoria) => categoria switch
    {
        CategoriaDeGasto.Insumos => "Serie1",
        CategoriaDeGasto.MaoDeObra => "Serie3",
        CategoriaDeGasto.Equipamentos or CategoriaDeGasto.Proprio => "Serie4",
        CategoriaDeGasto.Terceiros => "Serie5",
        CategoriaDeGasto.Impostos => "Serie6",
        _ => "Fora",
    };
}
