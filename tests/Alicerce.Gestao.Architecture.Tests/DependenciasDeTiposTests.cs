using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Assembly = System.Reflection.Assembly;

namespace Alicerce.Gestao.Architecture.Tests;

/// <summary>Regras da seção 4 do AGENTS.md sobre o que os tipos de cada camada usam.</summary>
public class DependenciasDeTiposTests
{
    private static readonly Assembly Domain = typeof(Alicerce.Gestao.Domain.ReferenciaDeAssembly).Assembly;
    private static readonly Assembly Application = typeof(Alicerce.Gestao.Application.ReferenciaDeAssembly).Assembly;
    private static readonly Assembly Infrastructure = typeof(Alicerce.Gestao.Infrastructure.ReferenciaDeAssembly).Assembly;
    private static readonly Assembly Presentation = typeof(Alicerce.Gestao.Presentation.ReferenciaDeAssembly).Assembly;

    private static readonly ArchUnitNET.Domain.Architecture Arquitetura =
        new ArchLoader().LoadAssemblies(Domain, Application, Infrastructure, Presentation).Build();

    [Theory]
    [InlineData("Domain", @"^(Microsoft\.Maui|System\.Net\.Http|System\.Text\.Json|Alicerce\.Gestao\.(Application|Infrastructure|Presentation|App))(\.|$)")]
    [InlineData("Application", @"^(Microsoft\.Maui|System\.Net\.Http|Alicerce\.Gestao\.(Infrastructure|Presentation|App))(\.|$)")]
    [InlineData("Infrastructure", @"^(Microsoft\.Maui|Alicerce\.Gestao\.(Presentation|App))(\.|$)")]
    [InlineData("Presentation", @"^(Microsoft\.Maui|Alicerce\.Gestao\.(Infrastructure|App))(\.|$)")]
    public void Camada_nao_depende_de_tipos_proibidos(string camada, string namespacesProibidos)
    {
        var assembly = new[] { Domain, Application, Infrastructure, Presentation }
            .Single(a => a.GetName().Name == $"Alicerce.Gestao.{camada}");

        Types().That().ResideInAssembly(assembly)
            .Should().NotDependOnAny(Types(true).That().ResideInNamespaceMatching(namespacesProibidos))
            .Check(Arquitetura);
    }
}
