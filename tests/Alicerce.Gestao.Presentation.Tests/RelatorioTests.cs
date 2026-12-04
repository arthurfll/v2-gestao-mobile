using Alicerce.Gestao.Domain.Contratos.Relatorio;
using Alicerce.Gestao.Presentation.Contratos.Relatorio;

namespace Alicerce.Gestao.Presentation.Tests;

public class RelatorioTests
{
    private const string Conta = "admin@exemplo.com";

    private static async Task<RelatorioViewModel> Abrir()
    {
        var principal = Telas.Principal(Conta);
        principal.Contratos.Abrir.Execute(null);
        principal.Subabas.Single(a => a.Pagina.Rota == "acompanhamento/relatorio").Abrir.Execute(null);
        var tela = Assert.IsType<RelatorioViewModel>(principal.Tela);
        await tela.CarregarCommand.ExecuteAsync(null);
        Assert.Null(tela.Erro);
        return tela;
    }

    [Fact]
    public async Task Abre_sem_filtros_com_os_quatro_indicadores_e_os_grupos()
    {
        var tela = await Abrir();

        Assert.Equal(["Todas as competências"], tela.Chips);
        Assert.Equal(4, tela.Cartoes.Count);
        Assert.NotEmpty(tela.Grupos);
        Assert.StartsWith("Pendências por BM", tela.TituloDaLista);
    }

    [Fact]
    public async Task Tocar_no_indicador_filtra_e_tocar_de_novo_desfaz()
    {
        var tela = await Abrir();
        var total = tela.Grupos.Sum(g => g.Count);

        tela.Cartoes[3].Alternar.Execute(null);

        Assert.True(tela.Cartoes[3].Marcado);
        Assert.StartsWith("Reajustes pendentes", tela.TituloDaLista);
        Assert.All(tela.Grupos.SelectMany(g => g), i => Assert.EndsWith("Reajuste", i.Subtitulo));

        tela.Cartoes[3].Alternar.Execute(null);

        Assert.Equal(total, tela.Grupos.Sum(g => g.Count));
    }

    [Fact]
    public async Task Periodo_invertido_recusa_o_formulario()
    {
        var tela = await Abrir();
        tela.Formulario.De = tela.Formulario.Iniciais[^1];
        tela.Formulario.Ate = tela.Formulario.Finais[1];

        await tela.AplicarCommand.ExecuteAsync(null);

        Assert.Equal(FiltrosDoRelatorio.AvisoDeIntervalo, tela.Aviso);
        Assert.Null(tela.Formulario.De!.Chave);
        Assert.Equal(["Todas as competências"], tela.Chips);
    }

    [Fact]
    public async Task Filtro_de_contrato_limita_as_obras_e_vira_chip()
    {
        var tela = await Abrir();
        var todas = tela.Formulario.Obras.Count;

        tela.Formulario.Contrato = tela.Formulario.Contratos[1];

        Assert.True(tela.Formulario.Obras.Count < todas);
        await tela.AplicarCommand.ExecuteAsync(null);
        Assert.Equal(tela.Formulario.Contratos[1].Rotulo, tela.Chips[0]);
        await tela.LimparCommand.ExecuteAsync(null);
        Assert.Equal(["Todas as competências"], tela.Chips);
    }

    [Fact]
    public async Task Tocar_no_BM_abre_a_ficha_com_os_recebimentos_e_voltar_fecha()
    {
        var tela = await Abrir();

        tela.Grupos[0][0].TocarCommand.Execute(null);
        await tela.Recebimentos;

        Assert.True(tela.FichaAberta);
        Assert.Equal(["Bruto", "Retenção", "Recebido ERP", "Saldo oficial"], tela.Ficha!.Datas.Select(d => d.Rotulo));
        Assert.NotEqual("Carregando…", tela.Ficha.Blocos[^1].Texto);
        Assert.True(tela.Voltar());
        Assert.False(tela.FichaAberta);
    }

    [Fact]
    public async Task Fonte_e_regras_traz_a_origem()
    {
        var tela = await Abrir();

        tela.AbrirFonteCommand.Execute(null);

        Assert.Contains("gold.vw_PrevisaoRecebimento.PendenteLiquido", tela.Ficha!.Observacao);
    }
}
