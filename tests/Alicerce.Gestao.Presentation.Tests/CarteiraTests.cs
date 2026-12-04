using Alicerce.Gestao.Presentation.Contratos.Carteira;
using Alicerce.Gestao.Presentation.Contratos.PorObra;

namespace Alicerce.Gestao.Presentation.Tests;

public class CarteiraTests
{
    private static async Task<(Alicerce.Gestao.Presentation.Navegacao.PrincipalViewModel, CarteiraViewModel)> Abrir()
    {
        var principal = Telas.Principal("admin@exemplo.com");
        principal.Contratos.Abrir.Execute(null);
        var tela = Assert.IsType<CarteiraViewModel>(principal.Tela);
        await tela.AtivarAsync();
        return (principal, tela);
    }

    [Fact]
    public async Task Mostra_cartoes_mapa_e_contratos()
    {
        var (_, tela) = await Abrir();

        Assert.Equal(5, tela.Indicadores.Count);
        Assert.NotEmpty(tela.Contratos);
        Assert.NotEmpty(tela.Mapa.Bolhas);
    }

    [Fact]
    public async Task Bolha_tocada_mostra_o_detalhe_e_tocar_de_novo_o_fecha()
    {
        var (_, tela) = await Abrir();
        var contrato = tela.Mapa.Bolhas[0].Contrato;

        tela.SelecionarNoMapaCommand.Execute(contrato);
        Assert.True(tela.TemSelecaoNoMapa);

        tela.SelecionarNoMapaCommand.Execute(contrato);
        Assert.False(tela.TemSelecaoNoMapa);
    }

    [Fact]
    public async Task Abrir_obra_fica_por_cima_e_o_voltar_do_aparelho_a_fecha()
    {
        var (principal, tela) = await Abrir();
        tela.SelecionarNoMapaCommand.Execute(tela.Mapa.Bolhas[0].Contrato);

        tela.AbrirDoMapaCommand.Execute(null);
        Assert.True(tela.ObraAberta);
        Assert.True(tela.Obra!.TemContrato);

        Assert.True(principal.Voltar());
        Assert.False(tela.ObraAberta);
    }

    [Fact]
    public async Task Situacao_escolhida_sobrevive_a_atualizacao()
    {
        var (_, tela) = await Abrir();
        tela.Situacoes[2].Escolher.Execute(null);
        var titulo = tela.TituloDaCarteira;

        await tela.AtivarAsync();

        Assert.True(tela.Situacoes[2].Selecionada);
        Assert.Equal(titulo, tela.TituloDaCarteira);
    }

    [Fact]
    public async Task Por_obra_abre_pela_aba_com_um_contrato_escolhido()
    {
        var (principal, _) = await Abrir();

        principal.Subabas.Single(s => s.Pagina.Rota == "porobra").Abrir.Execute(null);

        var tela = Assert.IsType<PorObraViewModel>(principal.Tela);
        await tela.AtivarAsync();
        Assert.True(tela.TemContrato);
        Assert.NotNull(tela.Contrato);
        Assert.Equal(5, tela.Indicadores.Count);
    }
}
