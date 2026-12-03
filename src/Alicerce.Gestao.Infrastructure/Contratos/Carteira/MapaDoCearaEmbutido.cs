using System.Text.Json;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Carteira;
using Alicerce.Gestao.Domain.Contratos.Carteira;

namespace Alicerce.Gestao.Infrastructure.Contratos.Carteira;

/// <summary>O mapa não vem da API: a web o serve como arquivo estático e o app o leva consigo.</summary>
public sealed class MapaDoCearaEmbutido : ILeitorDoMapaDoCeara
{
    private static readonly Lazy<IReadOnlyList<MunicipioDoMapa>> Municipios = new(Ler);

    public Task<Resultado<IReadOnlyList<MunicipioDoMapa>>> ObterAsync(CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(Resultado<IReadOnlyList<MunicipioDoMapa>>.Ok(Municipios.Value));
    }

    private static IReadOnlyList<MunicipioDoMapa> Ler()
    {
        using var documento = JsonDocument.Parse(GeometriaDoCeara.Json);
        return [.. documento.RootElement.EnumerateArray().Select(m => new MunicipioDoMapa(
            m.GetProperty("nome").GetString()!,
            [.. m.GetProperty("p").EnumerateArray().Select(anel => (IReadOnlyList<Coordenada>)
                [.. anel.EnumerateArray().Select(p => new Coordenada(p[0].GetDouble(), p[1].GetDouble()))])]))];
    }
}
