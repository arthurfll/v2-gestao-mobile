using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

public sealed record BarraDaFicha(string Nome, string Valor, IReadOnlyList<Segmento> Barra);
