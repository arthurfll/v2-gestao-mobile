namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Um recebimento.</summary>
/// <param name="Tipo">Ver <see cref="TiposDeEntrada"/>.</param>
public sealed record Entrada(
    DateOnly Data,
    decimal Valor,
    string Tipo,
    string Assunto,
    string Centro,
    string Erp,
    string Historico,
    string Cliente);
