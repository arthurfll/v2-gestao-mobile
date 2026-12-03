namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <param name="Aberta">Os filhos vêm logo abaixo.</param>
/// <param name="DoBloco">Total da linha de nível 1 a que pertence, para o "% do bloco".</param>
/// <param name="Escondidos">Quando maior que zero, é a linha "+ N beneficiários…" do pai <see cref="No"/>.</param>
public sealed record LinhaDaMatriz(NoDaMatriz No, bool Aberta, decimal? DoBloco, int Escondidos = 0);
