namespace Alicerce.Gestao.Presentation.Contratos.Painel;

/// <summary>Nomes dos tokens de cor das telas de contratos (Resources/Styles/Carteira.xaml).</summary>
public static class CoresDeContratos
{
    public const string Recebido = "ContratoRecebido";
    public const string NoOrgao = "ContratoNoOrgao";
    public const string AReceber = "ContratoAReceber";
    public const string SemPendencia = "ContratoSemPendencia";
    public const string Atencao = "ContratoAtencao";
    public const string Critico = "ContratoCritico";
    public const string Positivo = "ContratoPositivo";
    public const string NaEmpresa = "ContratoNaEmpresa";
    public const string SemData = "ContratoSemData";
    public const string AMedir = "ContratoAMedir";
    public const string Etiqueta = "Selo";
    public const string TextoDeEtiqueta = "Ink2";
    public const string EtiquetaAzul = "ContratoAzulClaro";
    public const string EtiquetaAmbar = "LancamentoBg";
    public const string TextoAmbar = "Lancamento";

    /// <summary><c>COR_NIVEL</c>: sem pendência no órgão, até 30 dias, 31 a 60, mais de 60.</summary>
    public static string DoNivel(int nivel) => nivel switch { 1 => AReceber, 2 => Atencao, 3 => Critico, _ => SemPendencia };
}
