using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Domain.Tests;

/// <summary>Os casos de frontend/testes/teste_resultado_reajustes_fase5.test.ts.</summary>
public class ResultadoDasObrasTests
{
    private static readonly DateOnly Jan = new(2025, 1, 1);
    private static readonly DateOnly Fev = new(2025, 2, 1);
    private static readonly DateOnly Mar = new(2025, 3, 1);

    private static MedicaoNoResultado Medicao(bool reajuste, DateOnly mes, decimal valor) =>
        new(1, 0, null, reajuste, mes, valor, string.Empty, 0, null, valor, null, false, null);

    private static RecebidoNoMes Recebido(DateOnly mes, decimal valor) => new(5, mes, valor);

    private static EventoDeRecebimento Reajuste(DateOnly mes, bool bloqueado = false) => new(5, mes, "REAJUSTE", "BM 1", bloqueado);

    private static LiquidoRecebido Agregado(DateOnly mes, decimal liquido) => new(5, mes, "REAJUSTE", liquido);

    [Fact]
    public void Economica_poe_reajuste_na_receita_e_fora_da_base()
    {
        var b = RegrasDoResultado.BaseEconomica([Medicao(false, Jan, 1000), Medicao(true, Fev, 300)]);

        Assert.Equal(1300, b.Receita);
        Assert.Equal(1000, b.BaseDoPercentual);
        Assert.Equal(300, b.ReajusteRecebido);
        Assert.Equal(0.2m, b.Margem(200));
    }

    [Fact]
    public void Obra_so_com_reajuste_nao_tem_percentual()
    {
        var b = RegrasDoResultado.BaseEconomica([Medicao(true, Jan, 500)]);

        Assert.Equal(0, b.BaseDoPercentual);
        Assert.Null(b.Margem(500));
    }

    [Fact]
    public void Financeira_tira_da_base_o_liquido_agregado_e_nao_a_soma_dos_eventos()
    {
        var b = RegrasDoResultado.BaseFinanceira(
            [Recebido(Jan, 1002)], [Reajuste(Jan), Reajuste(Jan), Reajuste(Jan)], [Agregado(Jan, 2)], []);

        Assert.Equal(1002, b.Receita);
        Assert.Equal(2, b.ReajusteRecebido);
        Assert.Equal(1000, b.BaseDoPercentual);
        Assert.False(b.Bloqueada);
    }

    [Fact]
    public void Reajuste_recebido_sem_agregado_fica_a_conferir_sem_esconder_o_dinheiro()
    {
        var b = RegrasDoResultado.BaseFinanceira([Recebido(Jan, 1002)], [Reajuste(Jan)], [], []);

        Assert.True(b.Bloqueada);
        Assert.Equal(0, b.ReajusteRecebido);
        Assert.Equal(1002, b.Receita);
        Assert.Null(b.Margem(1002));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Resposta_incompleta_fica_a_conferir(bool comAgregado, bool comConciliacao)
    {
        var b = RegrasDoResultado.BaseFinanceira(
            [Recebido(Jan, 1000)], [], comAgregado ? [] : null, comConciliacao ? [] : null);

        Assert.True(b.Bloqueada);
        Assert.Null(b.Margem(1000));
    }

    [Fact]
    public void Evento_ilegivel_e_conciliacao_divergente_bloqueiam()
    {
        var evento = RegrasDoResultado.BaseFinanceira([Recebido(Jan, 1000)], [new(5, Jan, "MEDICAO", "BM 1", true)], [], []);
        var conciliacao = RegrasDoResultado.BaseFinanceira(
            [Recebido(Jan, 700.01m)], [], [], [new(5, Jan, true, ["diferença contra o caixa"])]);

        Assert.True(evento.Bloqueada);
        Assert.Equal(["diferença contra o caixa"], conciliacao.Motivos);
    }

    [Fact]
    public void Parte_do_escritorio_e_proporcional_a_receita_das_obras()
    {
        Assert.Equal(100, new TaxaDoEscritorio(200, 0.1m, 2000).ParteDe(1000));
        Assert.Equal(200, new TaxaDoEscritorio(200, 0.1m, 2000).ParteDe(2000));
        Assert.Equal(0, new TaxaDoEscritorio(200, 0, 0).ParteDe(0));
    }

    [Fact]
    public void Margem_acima_de_cem_por_cento_mostra_o_custo_real_como_multiplo()
    {
        Assert.Equal("Custo = 0,1× o Recebido", TextoDoResultado.Margem(1200, 100, 1000, "Recebido", "Custo"));
        Assert.Equal("90%", TextoDoResultado.Margem(900, 100, 1000, "Recebido", "Custo"));
        Assert.Equal("—", TextoDoResultado.Margem(270, 30, 0, "Recebido", "Custo"));
    }

    [Theory]
    [InlineData(0.30, 0.10, false, true, SituacaoDaTendencia.SemComparacao)]
    [InlineData(0.30, 0.10, true, false, SituacaoDaTendencia.AConferir)]
    [InlineData(0.30, null, false, false, SituacaoDaTendencia.SemComparacao)]
    [InlineData(null, 0.10, false, false, SituacaoDaTendencia.SemDados)]
    [InlineData(0.30, 0.10, false, false, SituacaoDaTendencia.Melhorando)]
    [InlineData(0.05, 0.20, false, false, SituacaoDaTendencia.Piorando)]
    [InlineData(0.12, 0.10, false, false, SituacaoDaTendencia.Estavel)]
    public void Tendencia_so_compara_janelas_validas(
        double? ultimos3, double? periodo, bool bloqueio3, bool bloqueio, SituacaoDaTendencia esperada) =>
        Assert.Equal(esperada, RegrasDoResultado.Tendencia((decimal?)ultimos3, (decimal?)periodo, bloqueio3, bloqueio));

    [Fact]
    public void Percentual_indisponivel_fica_depois_das_obras_mensuraveis()
    {
        decimal?[] margens = [null, 0.5m, -0.2m];

        var ordem = margens.Order(Comparer<decimal?>.Create(RegrasDoResultado.CompararMargem)).ToList();

        Assert.Equal([-0.2m, 0.5m, null], ordem);
    }

    [Fact]
    public void Curva_acumula_o_bloqueio_so_a_partir_do_mes_dele()
    {
        var meses = RegrasDoResultado.BaseAcumulada([new(Jan, 1000, false), new(Fev, 0, true), new(Mar, 500, false)], 0, false);

        Assert.Equal([false, true, true], meses.Select(m => m.Bloqueado));
        Assert.Equal(1500, meses[2].Base);
    }

    [Fact]
    public void Estoque_zero_lancado_e_diferente_de_obra_sem_lancamento()
    {
        EstoqueNoResultado[] estoque = [new(1, 10, 0, Fev), new(2, 10, 500, null), new(3, 11, 1000, Jan)];

        var resumo = ResumoDoEstoque.De(estoque, k => k == 10);

        Assert.Equal(500, resumo.Total);
        Assert.Equal(2, resumo.Obras);
        Assert.Equal(1, resumo.SemLancamento);
        Assert.Equal([Fev], resumo.Competencias);
    }

    [Fact]
    public void Ocultar_obra_tira_os_centros_dela_e_mantem_ausente_o_que_veio_ausente()
    {
        var dados = new DadosDoResultado(
            new(2026, 10, 18), false,
            [new(10, "Obra A", "ATIVA", null, 1000, 0, true, true), new(9, "Obra Oculta", "ATIVA", null, 500, 0, true, false)],
            [new(5, "Obra A", TipoDeCentro.Obra, 10), new(9, "Obra Oculta", TipoDeCentro.Obra, 9)],
            [], [], [], [Recebido(Jan, 1000), new(9, Jan, 77)], [], [], [], [], null, null, []);

        var visiveis = dados.SemOcultos();

        Assert.Equal([5], visiveis.Centros.Select(c => c.Sk));
        Assert.Equal([1000m], visiveis.Recebidos.Select(r => r.Valor));
        Assert.Null(visiveis.LiquidosRecebidos);
        Assert.Null(visiveis.Conciliacao);
    }
}
