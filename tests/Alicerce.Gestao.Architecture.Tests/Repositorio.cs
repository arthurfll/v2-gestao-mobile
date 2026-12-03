using System.Xml.Linq;

namespace Alicerce.Gestao.Architecture.Tests;

/// <summary>Lê os arquivos de projeto do repositório, inclusive o do App, que os testes não compilam.</summary>
internal static class Repositorio
{
    private const string Solucao = "Alicerce.Gestao.slnx";

    public static XDocument Projeto(string camada)
    {
        var nome = $"Alicerce.Gestao.{camada}";
        return XDocument.Load(Path.Combine(Raiz(), "src", nome, $"{nome}.csproj"));
    }

    public static string[] ReferenciasDeProjeto(string camada) =>
        [.. Projeto(camada)
            .Descendants("ProjectReference")
            .Select(r => r.Attribute("Include")!.Value.Replace('\\', '/'))
            .Select(caminho => Path.GetFileNameWithoutExtension(caminho)["Alicerce.Gestao.".Length..])
            .Order(StringComparer.Ordinal)];

    private static string Raiz()
    {
        for (var pasta = new DirectoryInfo(AppContext.BaseDirectory); pasta is not null; pasta = pasta.Parent)
        {
            if (File.Exists(Path.Combine(pasta.FullName, Solucao)))
            {
                return pasta.FullName;
            }
        }

        throw new InvalidOperationException($"{Solucao} não encontrada acima de {AppContext.BaseDirectory}.");
    }
}
