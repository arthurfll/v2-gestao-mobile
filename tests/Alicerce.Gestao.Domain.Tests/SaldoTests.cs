using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Domain.Tests;

public class SaldoTests
{
    private static readonly ValoresDeSaldo Exemplo = new(100, 50, 30, 10, 500, 20, -5);

    [Fact]
    public void Formulas_da_planilha()
    {
        Assert.Equal(150, Exemplo.LimiteTotal);
        Assert.Equal(40, Exemplo.LimiteUtilizado);
        Assert.Equal(110, Exemplo.LimiteDisponivel);
        // Aplicado bloqueado não entra no saldo com limite.
        Assert.Equal(125, Exemplo.SaldoComLimite);
    }

    [Fact]
    public void Ajustes_entram_so_no_saldo_com_limite()
    {
        var indicadores = IndicadoresDeSaldo.Calcular([Exemplo, Exemplo], -25);

        Assert.Equal(new IndicadoresDeSaldo(-10, 220, 225, 1000), indicadores);
    }

    [Fact]
    public void Utilizado_acima_do_limite_e_negativos_nao_deixam_salvar()
    {
        var erros = ValidacaoDeSaldo.Validar(new(10, 0, 11, 1, -1, 0, -100), new HashSet<CampoDeSaldo>());

        Assert.Equal(
            [CampoDeSaldo.UtilizadoChequeEspecial, CampoDeSaldo.UtilizadoContaGarantida, CampoDeSaldo.AplicadoBloqueado],
            erros.Campos.Order());
        Assert.Equal(2, erros.Mensagens.Count);
    }

    [Fact]
    public void Saldo_em_conta_pode_ser_negativo() =>
        Assert.Empty(ValidacaoDeSaldo.Validar(new(SaldoEmConta: -1), new HashSet<CampoDeSaldo>()).Campos);

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 1)]
    public void So_o_Super_Admin_consegue_omitir_um_ajuste_gravado(bool superadmin, int enviados)
    {
        var dia = new DiaDeSaldo(
            new(2026, 12, 3), true, null, null, null, [], [new(7, "salários", -10)], [], true);

        var gravacao = GravacaoDoDia.Montar(dia, [], [new(null, "novo", 1)], superadmin);

        Assert.Equal(enviados, gravacao.Ajustes.Count);
    }
}
