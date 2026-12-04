using Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>Estados e navegação do Resultado, no modo simulado.</summary>
public class ResultadoTests
{
    private static async Task<ResultadoViewModel> Abrir(string email = "admin@exemplo.com")
    {
        var principal = Telas.Principal(email);
        principal.Contratos.Abrir.Execute(null);
        principal.Subabas.Single(s => s.Pagina.Rota == "resultado").Abrir.Execute(null);
        var tela = Assert.IsType<ResultadoViewModel>(principal.Tela);
        await tela.AtivarAsync();
        Assert.Null(tela.Erro);
        return tela;
    }

    private static void Abrir_a_primeira(ResultadoViewModel tela) => tela.Lista!.Itens[0].Acao!.Execute(null);

    [Fact]
    public async Task Voltar_fecha_a_obra_e_devolve_o_periodo_das_listas()
    {
        var tela = await Abrir();
        tela.Periodos[1].Escolher.Execute(null);
        Abrir_a_primeira(tela);

        Assert.True(tela.EmDetalhe);
        Assert.True(tela.Periodos[0].Marcada);
        Assert.Equal("Toda a obra", tela.Periodos[0].Rotulo);

        Assert.True(tela.Voltar());
        Assert.False(tela.EmDetalhe);
        Assert.True(tela.Periodos[1].Marcada);
        Assert.False(tela.Voltar());
    }

    [Fact]
    public async Task Atualizar_nao_volta_as_escolhas_ao_padrao()
    {
        var tela = await Abrir();
        tela.Tipos[1].Escolher.Execute(null);
        Abrir_a_primeira(tela);
        var titulo = tela.Titulo;
        tela.Obra!.Curvas[1].Escolher.Execute(null);
        tela.Obra.Categorias[0].Aberto = true;

        await tela.CarregarCommand.ExecuteAsync(null);

        Assert.Equal(titulo, tela.Titulo);
        Assert.True(tela.Tipos[1].Marcada);
        Assert.True(tela.Obra!.MesAMes);
        Assert.True(tela.Obra.Categorias[0].Aberto);
    }

    [Fact]
    public async Task Tocar_de_novo_no_mes_fecha_o_detalhe()
    {
        var tela = await Abrir();
        Abrir_a_primeira(tela);

        tela.Obra!.SelecionarMesDaCurvaCommand.Execute(0);
        Assert.True(tela.Obra.TemMesDaCurva);
        tela.Obra.SelecionarMesDaCurvaCommand.Execute(0);
        Assert.False(tela.Obra.TemMesDaCurva);
    }

    [Fact]
    public async Task Mostrar_todas_traz_a_obra_oculta()
    {
        var tela = await Abrir();
        tela.Vistas[1].Escolher.Execute(null);
        var antes = tela.Lista!.Itens.Count;
        Assert.True(tela.TemOcultas);

        tela.AlternarOcultasCommand.Execute(null);

        Assert.Equal(antes + 1, tela.Lista!.Itens.Count);
    }
}
