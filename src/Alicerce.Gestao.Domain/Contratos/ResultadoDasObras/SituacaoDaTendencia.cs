namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

public enum SituacaoDaTendencia
{
    /// <summary>A própria janela de 3 meses está bloqueada.</summary>
    AConferir,

    /// <summary>Faltou medição ou recebimento em algum dos 3 meses.</summary>
    SemDados,

    /// <summary>O período completo está bloqueado ou sem base: não há com o que comparar.</summary>
    SemComparacao,

    Melhorando,
    Piorando,
    Estavel,
}
