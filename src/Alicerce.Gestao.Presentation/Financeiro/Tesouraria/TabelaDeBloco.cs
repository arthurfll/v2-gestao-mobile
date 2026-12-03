namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Tabela da web; no celular cada linha vira um registro.</summary>
/// <param name="ColunaDoNome">Coluna que dá nome ao registro.</param>
/// <param name="ColunaDoValor">Coluna destacada à direita.</param>
public sealed record TabelaDeBloco(
    IReadOnlyList<string> Cabecalho, IReadOnlyList<IReadOnlyList<string>> Linhas, int ColunaDoNome, int ColunaDoValor,
    IReadOnlyList<string>? Total = null, int Destaque = -1) : BlocoDaMemoria;
