using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

public class FluxoDeCaixaTests
{
    private static async Task<(PrincipalViewModel Principal, FluxoDeCaixaViewModel Tela)> Abrir(string email = "admin@exemplo.com")
    {
        var principal = Telas.Principal(email);
        principal.Financeiro.Abrir.Execute(null);
        principal.Subabas.Single(s => s.Pagina.Rota == "fluxo").Abrir.Execute(null);
        var tela = Assert.IsType<FluxoDeCaixaViewModel>(principal.Tela);
        await tela.CarregarCommand.ExecuteAsync(null);
        return (principal, tela);
    }

    [Fact]
    public async Task Abre_no_ano_corrente_com_cartoes_graficos_e_matriz()
    {
        var (_, tela) = await Abrir();

        Assert.True(tela.TemDados, tela.Erro);
        Assert.Equal(5, tela.Resumo.Indicadores.Count);
        Assert.Equal(12, tela.Resumo.Mensal.Colunas.Count);
        Assert.Equal(2, tela.Resumo.Acumulado.Series.Count);
        Assert.Contains(tela.Detalhamento.Itens, i => i.Rotulo == "(+) ENTRADAS");
        Assert.True(tela.Detalhamento.TemResultado);
    }

    [Fact]
    public async Task Linha_aberta_leva_aos_lancamentos_e_a_ficha_e_o_voltar_fecha_um_de_cada_vez()
    {
        var (principal, tela) = await Abrir();
        tela.NoDetalhamento = true;
        tela.Detalhamento.EscolhasDeModo.Single(e => e.Rotulo == "Beneficiário").Escolher.Execute(null);

        tela.Detalhamento.Itens[0].Abrir!.Execute(null);
        tela.Linha!.Colunas[0].Abrir!.Execute(null);
        tela.Gaveta!.Itens[0].Abrir!.Execute(null);

        Assert.True(tela.TemFicha);
        Assert.True(principal.Voltar());
        Assert.False(tela.TemFicha);
        Assert.True(principal.Voltar());
        Assert.False(tela.TemGaveta);
        Assert.True(principal.Voltar());
        Assert.False(tela.TemLinha);
        Assert.Same(tela, principal.Tela);
    }

    [Fact]
    public async Task Fechar_uma_linha_aberta_pelo_nivel_baixa_o_nivel()
    {
        var (_, tela) = await Abrir();
        tela.Detalhamento.EscolhasDeNivel[1].Escolher.Execute(null);
        var abertas = tela.Detalhamento.Itens.Count;

        tela.Detalhamento.Itens.First(i => i.Aberta).Alternar!.Execute(null);

        Assert.Equal(1, tela.Estado!.Nivel);
        Assert.True(tela.Detalhamento.Itens.Count < abertas);
    }

    [Fact]
    public async Task Atualizar_mantem_ano_filtros_aba_e_coluna()
    {
        var (_, tela) = await Abrir();
        tela.Filtros.Tipo = tela.Filtros.OpcoesDeTipo.Single(o => o.Chave == TiposDeDespesa.Banco);
        tela.Periodo.Anos.Single(a => a.Rotulo == "2025").Escolher.Execute(null);
        tela.NoDetalhamento = true;
        tela.Detalhamento.Coluna = tela.Detalhamento.OpcoesDeColuna[2];
        var coluna = tela.Detalhamento.Coluna;

        await tela.CarregarCommand.ExecuteAsync(null);

        Assert.True(tela.NoDetalhamento);
        Assert.Equal(2025, tela.Estado!.Ano);
        Assert.Equal(TiposDeDespesa.Banco, tela.Estado.Tipo);
        Assert.Equal(coluna, tela.Detalhamento.Coluna);
        Assert.False(tela.Detalhamento.TemResultado);
    }

    [Fact]
    public async Task Mes_tocado_no_grafico_pode_filtrar_a_tela()
    {
        var (_, tela) = await Abrir();

        tela.Resumo.SelecionarMesCommand.Execute(2);
        tela.Resumo.FiltrarOMesCommand.Execute(null);

        Assert.Equal(new(TipoDePeriodo.Mes, 3), tela.Estado!.Periodo);
        Assert.True(tela.TemLigados);
    }

    [Fact]
    public async Task Busca_filtra_pelo_beneficiario_e_abre_a_ficha()
    {
        var (_, tela) = await Abrir();

        tela.Filtros.Busca = "pedreira";
        tela.Filtros.Achados[0].Escolher.Execute(null);

        Assert.Equal("11111111", tela.Estado!.Beneficiario);
        Assert.Equal("PEDREIRA FICTICIA LTDA", tela.Ficha!.Nome);
        Assert.Equal(4, tela.Ficha.Quadros.Count);
    }
}
