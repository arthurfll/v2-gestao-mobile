using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

internal sealed class ObraGravada(int id, DadosDaObra dados)
{
    public int Id => id;

    /// <summary>Os centros ativos são os de <see cref="DadosDaObra.Centros"/>; o primeiro é o principal.</summary>
    public DadosDaObra Dados { get; set; } = dados;

    public string? ConferirRobo { get; set; }
}
