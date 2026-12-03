namespace Alicerce.Gestao.Architecture.Tests;

/// <summary>Regras da seção 4 do AGENTS.md sobre os arquivos de projeto.</summary>
public class ProjetosTests
{
    [Theory]
    [InlineData("Domain", new string[0])]
    [InlineData("Application", new[] { "Domain" })]
    [InlineData("Infrastructure", new[] { "Application", "Domain" })]
    [InlineData("Presentation", new[] { "Application", "Domain" })]
    [InlineData("App", new[] { "Application", "Domain", "Infrastructure", "Presentation" })]
    public void Camada_referencia_somente_o_permitido(string camada, string[] permitidas)
    {
        Assert.Equal(permitidas, Repositorio.ReferenciasDeProjeto(camada));
    }

    [Fact]
    public void Domain_nao_usa_pacotes()
    {
        Assert.Empty(Repositorio.Projeto("Domain").Descendants("PackageReference"));
    }

    [Theory]
    [InlineData("Domain")]
    [InlineData("Application")]
    [InlineData("Infrastructure")]
    [InlineData("Presentation")]
    public void Camada_sem_aparelho_usa_net_puro_e_nao_liga_o_maui(string camada)
    {
        var projeto = Repositorio.Projeto(camada);

        Assert.Equal("net11.0", Assert.Single(projeto.Descendants("TargetFramework")).Value);
        Assert.Empty(projeto.Descendants("TargetFrameworks"));
        Assert.Empty(projeto.Descendants("UseMaui"));
    }
}
