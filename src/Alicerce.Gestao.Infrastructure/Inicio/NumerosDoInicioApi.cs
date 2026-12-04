using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Domain.Inicio;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Inicio;

public sealed class NumerosDoInicioApi(ClienteApi api) : ILeitorDosNumerosDoInicio
{
    private const string SemCompras =
        "Números de Compras indisponíveis — confira a carga do ERP/DataMart e tente novamente";

    public Task<Resultado<NumerosDoInicio>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/painel/inicio", JsonDoInicio.Default.NumerosDoInicioDto, Mapear, cancelamento);

    private static NumerosDoInicio Mapear(NumerosDoInicioDto d) => new(
        DataDaApi.Dia(d.Hoje),
        d.ComprasErro switch
        {
            null => null,
            true => new ResumoCompras(null, true, SemCompras),
            false => new ResumoCompras(d.ComprasTotalAno, false, d.ComprasAtrasados ?? "—"),
        });
}
