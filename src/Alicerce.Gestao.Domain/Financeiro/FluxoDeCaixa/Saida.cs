namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Um pagamento.</summary>
/// <param name="Beneficiario">Raiz do CNPJ, CPF ou "N:NOME" quando não há documento.</param>
/// <param name="Tipo">Tipo do gasto, decidido no servidor (<see cref="TiposDeDespesa"/>).</param>
public sealed record Saida(
    DateOnly Data,
    decimal Valor,
    string Beneficiario,
    string Obra,
    string Grupo,
    string Subgrupo,
    string Erp,
    string Tipo,
    string Numero,
    string Historico);
