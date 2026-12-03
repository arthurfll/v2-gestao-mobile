using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

public class ContasAPagarTests
{
    private static (PrincipalViewModel Principal, ContasAPagarViewModel Tela) Abrir()
    {
        var principal = Telas.Principal("admin@exemplo.com");
        principal.Financeiro.Abrir.Execute(null);
        principal.Subabas.Single(s => s.Pagina.Rota == "contaspagar").Abrir.Execute(null);
        return (principal, Assert.IsType<ContasAPagarViewModel>(principal.Tela));
    }

    [Fact]
    public async Task Abre_na_agenda_com_cartoes_grafico_e_titulos()
    {
        var (_, tela) = Abrir();
        await tela.CarregarCommand.ExecuteAsync(null);

        Assert.True(tela.TemDados, tela.Erro);
        Assert.True(tela.ResumoDaAgenda);
        Assert.Equal(4, tela.Agenda.Cartoes.Count);
        Assert.NotEmpty(tela.Agenda.Grafico.Colunas);
        Assert.NotEmpty(tela.Agenda.Onde);
        Assert.Contains(tela.Agenda.Itens, i => i.EhTitulo);
        Assert.NotEmpty(tela.Divida.Contratos);
    }

    [Fact]
    public void Cartao_dos_vencidos_troca_o_grafico_pelo_mapa_de_credores()
    {
        var (_, tela) = Abrir();

        tela.Agenda.Cartoes[0].Tocar!.Execute(null);

        Assert.True(tela.Agenda.MostrandoVencidos);
        Assert.NotEmpty(tela.Agenda.Vencidos);
        Assert.Equal("r", tela.Agenda.Estado.Dimensao);
    }

    [Fact]
    public void Barra_escolhida_leva_a_lista_e_o_voltar_fecha_detalhe_e_filtros()
    {
        var (principal, tela) = Abrir();

        tela.Agenda.SelecionarBarraCommand.Execute(0);
        tela.Agenda.VerTitulosCommand.Execute(null);

        Assert.True(tela.ListaDaAgenda);
        Assert.True(tela.Agenda.TemBarra);
        tela.Agenda.Itens.First(i => i.EhTitulo).Abrir!.Execute(null);
        Assert.True(tela.TemFicha);
        Assert.True(principal.Voltar());
        Assert.False(tela.TemFicha);
        tela.Agenda.Filtros.AbrirCommand.Execute(null);
        Assert.True(principal.Voltar());
        Assert.False(tela.Agenda.Filtros.Abertos);
        Assert.Same(tela, principal.Tela);
    }

    [Fact]
    public async Task Atualizar_mantem_visao_aba_filtros_e_periodo()
    {
        var (_, tela) = Abrir();
        tela.Agenda.Filtros.Erp = tela.Agenda.Filtros.OpcoesDeErp.Single(o => o.Chave == Erps.G90);
        tela.Agenda.EscolhasDePeriodo.Single(e => e.Rotulo == "Tudo").Escolher.Execute(null);
        tela.EmDivida = true;
        tela.NaLista = true;

        await tela.CarregarCommand.ExecuteAsync(null);

        Assert.True(tela.ListaDaDivida);
        Assert.Equal(Erps.G90, tela.Agenda.Estado.Filtros.Erp);
        Assert.Equal(Periodos.Tudo, tela.Agenda.Estado.Periodo);
    }

    [Fact]
    public void Faixa_livre_filtra_pelo_que_se_digita()
    {
        var (_, tela) = Abrir();

        tela.Agenda.Filtros.Valor = tela.Agenda.Filtros.OpcoesDeValor.Single(o => o.Chave == FaixasDeValor.Livre);
        tela.Agenda.Filtros.Minimo = "5.000";

        Assert.Equal(5000m, tela.Agenda.Estado.Filtros.Minimo);
        Assert.True(tela.Agenda.Filtros.TemLigados);
    }
}
