using Alicerce.Gestao.Domain.Contratos.Carteira;

namespace Alicerce.Gestao.Presentation.Contratos.Carteira;

/// <param name="Raio">Em pontos de tela: cresce com a raiz do saldo a medir.</param>
/// <param name="Cor">Token: a pendência mais parada no órgão.</param>
public sealed record BolhaDoMapa(int Contrato, Coordenada Centro, double Raio, string Cor, bool Selecionada, string Nome);
