using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Domain.Lancamentos.Estoques;

/// <summary>Porte de <c>valorEstoque</c> e <c>textoEstoqueNoBlur</c> (frontend/src/formato.ts).</summary>
public readonly record struct ValorDigitado(bool EmBranco, decimal? Numero)
{
    /// <summary>Digitado e que não serve: não é número ou é negativo.</summary>
    public bool Invalido => !EmBranco && Numero is not >= 0;

    public static ValorDigitado De(string? texto) => string.IsNullOrWhiteSpace(texto)
        ? new(true, null)
        : new(false, LeitorDeNumero.Ler(texto.Trim()));

    /// <summary>Só ao sair do campo: número válido sai com duas casas; branco e inválido ficam como vieram.</summary>
    public static string AoSairDoCampo(string texto) =>
        De(texto) is { EmBranco: false, Numero: { } n } ? Formato.Numero(n) : texto;
}
