namespace Alicerce.Gestao.Presentation.Tests;

public class PrincipalTests
{
    [Fact]
    public void Abre_na_home_e_as_demais_areas_ficam_em_Mais()
    {
        var tela = Telas.Principal("admin@exemplo.com");

        Assert.True(tela.MostrandoInicio);
        Assert.True(tela.Inicio.Selecionado);
        Assert.False(tela.MostrandoSubabas);
        Assert.True(tela.Financeiro.Visivel && tela.Contratos.Visivel && tela.Compras.Visivel);
        Assert.Equal(["Conferência", "Lançamentos", "Administração"], tela.MenuMais.Areas.Select(a => a.Titulo));
    }

    [Fact]
    public void Area_mostra_os_submodulos_em_cima_e_reabre_onde_ficou()
    {
        var tela = Telas.Principal("admin@exemplo.com");

        tela.Financeiro.Abrir.Execute(null);
        Assert.Equal(["Tesouraria", "Fluxo de caixa", "Contas a pagar", "Folha e estrutura"], tela.Subabas.Select(a => a.Titulo));
        tela.Subabas[2].Abrir.Execute(null);
        tela.Inicio.Abrir.Execute(null);
        tela.Financeiro.Abrir.Execute(null);

        Assert.Equal("Contas a pagar", tela.PaginaAtual?.Titulo);
        var marcada = Assert.Single(tela.Subabas, a => a.Selecionada);
        Assert.Equal("sub_contaspagar_ativa.png", marcada.Icone);
        Assert.Equal("aba_financeiro_ativa.png", tela.Financeiro.Icone);
        Assert.False(tela.Inicio.Selecionado);
    }

    [Fact]
    public void Area_aberta_por_Mais_mantem_Mais_marcado()
    {
        var tela = Telas.Principal("admin@exemplo.com");

        tela.Mais.Abrir.Execute(null);
        Assert.True(tela.MostrandoMais);
        tela.MenuMais.Areas.Single(a => a.Titulo == "Lançamentos").Abrir.Execute(null);

        Assert.False(tela.MostrandoMais);
        Assert.True(tela.Lancamento);
        Assert.True(tela.Mais.Selecionado);
    }

    [Fact]
    public void Sem_permissao_o_lugar_some_e_a_home_e_a_primeira_area_liberada()
    {
        var tela = Telas.Principal("obras@exemplo.com");

        Assert.False(tela.Financeiro.Visivel);
        Assert.False(tela.Compras.Visivel);
        Assert.Equal("Contratos", tela.Titulo);
        Assert.False(tela.Voltar());
    }

    [Fact]
    public void Voltar_leva_a_home_e_na_home_deixa_o_sistema_agir()
    {
        var tela = Telas.Principal("admin@exemplo.com");
        tela.Compras.Abrir.Execute(null);

        Assert.True(tela.Voltar());
        Assert.True(tela.MostrandoInicio);
        Assert.False(tela.Voltar());
    }
}
