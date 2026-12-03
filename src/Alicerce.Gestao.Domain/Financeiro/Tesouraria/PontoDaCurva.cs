namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Recebimento real: dias depois do fim da competência e valor.</summary>
public sealed record PontoDaCurva(int Dias, decimal Valor);
