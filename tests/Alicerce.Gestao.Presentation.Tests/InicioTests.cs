using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Tests;

public class InicioTests
{
    [Fact]
    public async Task Mostra_as_tres_portas_com_os_numeros()
    {
        var inicio = Telas.Principal("admin@exemplo.com").PainelInicial;

        await inicio.CarregarCommand.ExecuteAsync(null);

        Assert.Equal(["Financeiro", "Contratos", "Compras"], inicio.Portas.Select(p => p.Titulo));
        Assert.Equal("03 · ACESSAR", inicio.Portas[2].Numero);
        Assert.Equal([null, "porta1.jpg", "porta2.jpg"], inicio.Portas.Select(p => p.Foto));
        Assert.Equal("−R$ 1,3 mi", inicio.Portas[0].Valor);
        Assert.Equal(7, inicio.Portas[0].Meses.Count);
        Assert.Equal(1d, inicio.Portas[1].Etapas.Max(e => e.Fracao));
    }

    // Defeito (04/12/2026): o aviso de "somente consulta" fazia o Início chamar de fictícios os números reais.
    [Theory]
    [InlineData("Versão somente consulta.", false, false)]
    [InlineData("Modo demonstração.", true, true)]
    [InlineData(null, false, false)]
    public void So_o_modo_demonstracao_chama_os_numeros_de_ficticios(string? texto, bool ficticios, bool esperado)
    {
        var tela = Telas.Principal("admin@exemplo.com", aviso: new AvisoDeAmbiente(texto, ficticios));

        Assert.Equal(esperado, tela.PainelInicial.DadosFicticios);
    }

    [Fact]
    public void Porta_atalho_e_numeracao_seguem_a_permissao()
    {
        var porta = Assert.Single(Telas.Principal("obras@exemplo.com").PainelInicial.Portas);

        Assert.Equal("01 · ACESSAR", porta.Numero);
        Assert.Equal(["Carteira", "Por obra"], porta.Atalhos.Select(a => a.Titulo));
    }

    [Fact]
    public void Atalho_leva_a_area_e_ao_submodulo()
    {
        var tela = Telas.Principal("admin@exemplo.com");

        tela.PainelInicial.Portas[1].Atalhos[2].Abrir!.Execute(null);

        Assert.Equal("Contratos", tela.Titulo);
        Assert.Equal("Por obra", tela.PaginaAtual?.Titulo);
        Assert.True(tela.Contratos.Selecionado);
    }

    [Fact]
    public async Task Sem_numeros_as_portas_continuam_abrindo_e_o_erro_aparece()
    {
        var inicio = Telas.Principal("admin@exemplo.com", semNumeros: true).PainelInicial;

        await inicio.CarregarCommand.ExecuteAsync(null);

        Assert.True(inicio.TemErro);
        Assert.All(inicio.Portas, p => Assert.Equal("—", p.Valor));
    }
}
