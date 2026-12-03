using Alicerce.Gestao.Presentation.Lancamentos.Estoques;

namespace Alicerce.Gestao.Presentation.Tests;

public class EstoqueTests
{
    private static EstoqueViewModel Abrir()
    {
        var principal = Telas.Principal("admin@exemplo.com");
        principal.Mais.Abrir.Execute(null);
        principal.MenuMais.Areas.Single(a => a.Titulo == "Lançamentos").Abrir.Execute(null);
        principal.Subabas.Single(s => s.Pagina.Rota == "estoque").Abrir.Execute(null);
        return Assert.IsType<EstoqueViewModel>(principal.Tela);
    }

    [Fact]
    public async Task Grava_so_as_obras_preenchidas()
    {
        var tela = Abrir();
        Assert.Equal("Mês não lançado", tela.Situacao);
        var obras = tela.Contratos.SelectMany(c => c.Obras).ToList();

        obras[0].Texto = "1.000";
        await tela.SalvarCommand.ExecuteAsync(null);

        Assert.Equal("Salvo: 1 novo(s), 0 alterado(s).", tela.Mensagem);
        Assert.Equal("1 de 3", tela.Preenchidas);
        Assert.Equal("R$ 1.000,00", tela.Total);
    }

    [Fact]
    public void Copiar_preenche_so_o_que_esta_em_branco_e_mostra_a_variacao()
    {
        var tela = Abrir();
        var obras = tela.Contratos.SelectMany(c => c.Obras).ToList();
        obras[0].Texto = "200.000";

        tela.CopiarAnteriorCommand.Execute(null);

        Assert.Equal("200.000", obras[0].Texto);
        Assert.Equal("Variação: +R$ 17.699,60", obras[0].Variacao);
        Assert.Equal("Variação: igual", obras[1].Variacao);
        Assert.Equal(string.Empty, obras[2].Texto);
    }

    [Fact]
    public void Valor_negativo_nao_deixa_salvar()
    {
        var tela = Abrir();

        tela.Contratos[0].Obras[0].Texto = "-5";

        Assert.True(tela.TemInvalidos);
        Assert.False(tela.SalvarCommand.CanExecute(null));
    }
}
