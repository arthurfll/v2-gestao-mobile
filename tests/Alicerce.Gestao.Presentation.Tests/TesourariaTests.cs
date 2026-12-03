using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

public class TesourariaTests
{
    private static (PrincipalViewModel Principal, TesourariaViewModel Tela) Abrir(string email = "admin@exemplo.com")
    {
        var principal = Telas.Principal(email);
        principal.Financeiro.Abrir.Execute(null);
        principal.Subabas.Single(s => s.Pagina.Rota == "tesouraria").Abrir.Execute(null);
        return (principal, Assert.IsType<TesourariaViewModel>(principal.Tela));
    }

    [Fact]
    public void Abre_com_os_cinco_cartoes_e_o_cenario_base()
    {
        var (_, tela) = Abrir("financeiro@exemplo.com");

        Assert.True(tela.MostrandoPainel);
        Assert.Equal(5, tela.Cartoes.Count);
        Assert.Equal("Base", tela.Cenarios.Single(c => c.Marcada).Rotulo);
        Assert.False(tela.Modificado);
        Assert.Equal(21, tela.Grafico.Semanas.Count);
        Assert.Equal(8, tela.Cascata.Count);
    }

    [Fact]
    public async Task Atualizar_mantem_o_cenario_a_simulacao_e_o_que_estava_aberto()
    {
        var (_, tela) = Abrir();
        tela.Cenarios.Single(c => c.Rotulo == "Pessimista").Escolher.Execute(null);
        tela.Controles.Atrasos.Single(f => f.Rotulo == "30d").Escolher.Execute(null);
        tela.Cartoes[1].Aberto = true;

        await tela.CarregarCommand.ExecuteAsync(null);

        Assert.Equal("Pessimista", tela.Cenarios.Single(c => c.Marcada).Rotulo);
        Assert.Equal("30d", tela.Controles.Atrasos.Single(f => f.Marcada).Rotulo);
        Assert.True(tela.Cartoes[1].Aberto);
        tela.RestaurarCommand.Execute(null);
        Assert.False(tela.Modificado);
    }

    [Fact]
    public void Barra_da_cascata_abre_a_conta_e_o_voltar_a_fecha_primeiro()
    {
        var (principal, tela) = Abrir();

        tela.Cascata[1].Abrir.Execute(null);

        Assert.True(tela.Gaveta.Aberta);
        Assert.Equal("A receber", tela.Gaveta.Abas.Single(a => a.Marcada).Rotulo);
        Assert.NotEmpty(tela.Gaveta.Itens);
        Assert.True(principal.Voltar());
        Assert.False(tela.Gaveta.Aberta);
        Assert.Same(tela, principal.Tela);
    }

    [Fact]
    public void Semana_projetada_leva_a_conta_dela()
    {
        var (_, tela) = Abrir();

        tela.SelecionarSemanaCommand.Execute(tela.Grafico.Realizadas + 3);
        tela.VerContaDaSemanaCommand.Execute(null);

        Assert.True(tela.Gaveta.Aberta);
        Assert.Equal("Semana 4", tela.Gaveta.Abas.Single(a => a.Marcada).Rotulo);
    }

    [Fact]
    public void Como_ler_mostra_as_premissas_sem_abas()
    {
        var (_, tela) = Abrir();

        tela.ComoLerCommand.Execute(null);

        Assert.Equal("Premissas da Tesouraria", tela.Gaveta.Titulo);
        Assert.False(tela.Gaveta.TemAbas);
    }

    [Fact]
    public void Obra_terminando_entra_e_sai_da_simulacao()
    {
        var (_, tela) = Abrir();
        var obras = tela.Controles.Obras.Count;

        tela.Controles.AdicionarFimCommand.Execute(null);

        Assert.True(tela.Simulando);
        Assert.Equal(obras - 1, tela.Controles.Obras.Count);
        Assert.Single(tela.Controles.Fins).Remover.Execute(null);
        Assert.False(tela.Simulando);
    }
}
