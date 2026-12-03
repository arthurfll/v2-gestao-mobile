using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Lancamentos.Obras;

public static class RotulosDeObra
{
    public static string Regime(RegimeDeRetencao regime) => regime switch
    {
        RegimeDeRetencao.PercentualFixo => "Percentual fixo",
        RegimeDeRetencao.PorServico => "Por tipo de serviço (SOP)",
        _ => "Informado",
    };

    public static string Orgao(OrgaoDaObra orgao) => orgao switch
    {
        OrgaoDaObra.Edificacoes => "SOP Edificações",
        OrgaoDaObra.Rodovias => "SOP Rodovias",
        _ => "Outro / prefeitura",
    };

    /// <summary>A regra como a tabela de obras a resume.</summary>
    public static string Regra(ObraCadastrada obra) => Regime(obra.Regime) + obra.Regime switch
    {
        RegimeDeRetencao.PercentualFixo => $" · {Formato.Numero(obra.Pct ?? 0)}%",
        RegimeDeRetencao.PorServico when obra.AliqIr != ObraCadastrada.IrPadrao => $" · IR {Formato.Numero(obra.AliqIr)}%",
        _ => string.Empty,
    };
}
