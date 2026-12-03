using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <param name="Nivel">A pendência mais parada no órgão entre as do contrato.</param>
public sealed record ContratoNoMapa(ContratoAnalisado Contrato, int Nivel);
