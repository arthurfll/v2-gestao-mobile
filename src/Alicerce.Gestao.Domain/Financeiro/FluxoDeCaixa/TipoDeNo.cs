namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

public enum TipoDeNo
{
    Saidas,
    Entradas,

    /// <summary>Entradas menos saídas (uma obra).</summary>
    Resultado,
}
