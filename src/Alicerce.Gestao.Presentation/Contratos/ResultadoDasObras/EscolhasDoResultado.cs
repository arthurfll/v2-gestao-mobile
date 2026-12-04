using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>
/// O que o usuário escolheu. Vive enquanto a tela vive: uma atualização dos dados não volta nada ao padrão
/// (estado de contexto, 18/10/2026).
/// </summary>
public sealed class EscolhasDoResultado
{
    public TipoDeAnalise Tipo { get; set; } = TipoDeAnalise.Economica;

    public VistaDoResultado Vista { get; set; } = VistaDoResultado.EmExecucao;

    public TipoDePeriodo Periodo { get; set; } = TipoDePeriodo.Tudo;

    /// <summary>O período que as listas voltam a usar ao fechar a obra.</summary>
    public TipoDePeriodo PeriodoDasListas { get; set; } = TipoDePeriodo.Tudo;

    public DateOnly? De { get; set; }

    public DateOnly? Ate { get; set; }

    public int? Obra { get; set; }

    public CurvaDaObra Curva { get; set; } = CurvaDaObra.Acumulado;

    public bool TodasAsObras { get; set; }

    public bool TodasAsMedicoes { get; set; }

    public int MesDaEmpresa { get; set; } = -1;

    public int MesDaCurva { get; set; } = -1;

    public int MesDoCaixa { get; set; } = -1;

    public void AbrirObra(int contrato)
    {
        PeriodoDasListas = Obra is null ? Periodo : PeriodoDasListas;
        Obra = contrato;
        Periodo = TipoDePeriodo.Tudo;
        TodasAsMedicoes = false;
        EsquecerMeses();
    }

    public void FecharObra()
    {
        Obra = null;
        Periodo = PeriodoDasListas;
        EsquecerMeses();
    }

    /// <summary>Mudou o período ou o tipo: a posição tocada no gráfico passa a ser outro mês.</summary>
    public void EsquecerMeses() => MesDaEmpresa = MesDaCurva = MesDoCaixa = -1;
}
