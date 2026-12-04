using System.Globalization;
using System.Text.Json;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Financeiro.FolhaDePagamento;

public sealed class FolhaApi(ClienteApi api) : ILeitorDaFolha
{
    public Task<Resultado<DadosDaFolha>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/folha", JsonDaFolha.Default.FolhaDto, Mapear, cancelamento);

    internal static DadosDaFolha Mapear(FolhaDto d) => new(
        DataDaApi.Dia(d.Hoje),
        [.. Linhas(d.Mes, 4).Select(x => new ValorMensal(x.Mes(0), x.Texto(1), x.Texto(2), x.Valor(3)))],
        [.. Linhas(d.FolhaCentro, 4).Select(x => new ValorPorCentro(x.Mes(0), x.Texto(1), x.Texto(2), x.Valor(3)))],
        [.. Linhas(d.ContratoCentro, 2).Select(x => new CentroDoContrato(x.Texto(0), x.Texto(1)))],
        [.. Linhas(d.Medido, 3).Select(x => new MedidoMensal(x.Mes(0), x.Texto(1), x.Valor(2)))],
        [.. Linhas(d.APagar, 4).Select(x => new FolhaAPagar(x.Mes(0), x.Texto(1), x.Valor(2), x.Dia(3)))],
        [.. Linhas(d.Lanc, 8).Select(x => new LancamentoDaFolha(
            x.Dia(0), x.Texto(1), x.Texto(2), x.Texto(3), x.Texto(4), x.Valor(5), x.Texto(6), x.Texto(7)))],
        d.CentrosExcluidos,
        d.D13.ToDictionary(p => int.Parse(p.Key, CultureInfo.InvariantCulture), p => Decimo(p.Value)));

    private static IEnumerable<LinhaPosicional> Linhas(List<JsonElement> linhas, int colunas) =>
        linhas.Select(l => new LinhaPosicional(l, colunas));

    // ano → [antes de novembro, novembro–dezembro]
    private static DecimoTerceiroPago Decimo(JsonElement valores)
    {
        var linha = new LinhaPosicional(valores, 2);
        return new(linha.Valor(0), linha.Valor(1));
    }
}
