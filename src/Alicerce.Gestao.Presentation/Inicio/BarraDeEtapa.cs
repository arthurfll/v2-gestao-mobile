using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Presentation.Inicio;

/// <summary><c>Fracao</c> é o tamanho da barra em relação à maior etapa.</summary>
public sealed record BarraDeEtapa(string Nome, string Valor, double Fracao, EtapaAReceber Etapa)
{
    public bool SemProtocolo => Etapa == EtapaAReceber.SemProtocolo;

    public bool Reajustes => Etapa == EtapaAReceber.Reajustes;
}
