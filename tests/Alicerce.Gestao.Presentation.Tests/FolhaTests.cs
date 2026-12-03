using Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

public class FolhaTests
{
    private static (PrincipalViewModel Principal, FolhaViewModel Folha) Abrir(string email = "admin@exemplo.com")
    {
        var principal = Telas.Principal(email);
        principal.Financeiro.Abrir.Execute(null);
        principal.Subabas.Single(s => s.Pagina.Rota == "folha").Abrir.Execute(null);
        return (principal, Assert.IsType<FolhaViewModel>(principal.Tela));
    }

    [Fact]
    public void Filtrar_por_obra_e_voltar_a_todas()
    {
        var (_, tela) = Abrir();
        Assert.True(tela.TemDados);
        Assert.Equal(5, tela.Indicadores.Count);

        tela.Obras[0].Abrir.Execute(null);

        Assert.True(tela.ObraFiltrada);
        Assert.Single(tela.Obras, o => o.Selecionada);
        tela.TodasAsObrasCommand.Execute(null);
        Assert.False(tela.ObraFiltrada);
    }

    [Fact]
    public void Mes_tocado_abre_os_lancamentos_e_o_voltar_os_fecha_primeiro()
    {
        var (principal, tela) = Abrir();

        tela.SelecionarMesCommand.Execute(0);
        tela.VerLancamentosCommand.Execute(null);

        Assert.True(tela.Gaveta.Aberta);
        Assert.NotEmpty(tela.Gaveta.Linhas);
        Assert.True(principal.Voltar());
        Assert.False(tela.Gaveta.Aberta);
        Assert.Same(tela, principal.Tela);
    }

    [Fact]
    public async Task Atualizar_mantem_os_filtros()
    {
        var (_, tela) = Abrir();
        tela.Tipo = tela.Tipos.Single(t => t.Chave == "ENC");

        await tela.CarregarCommand.ExecuteAsync(null);

        Assert.Equal("ENC", tela.Tipo?.Chave);
        Assert.StartsWith("Encargos (INSS, FGTS)", tela.TituloDoGrafico, StringComparison.Ordinal);
    }
}
