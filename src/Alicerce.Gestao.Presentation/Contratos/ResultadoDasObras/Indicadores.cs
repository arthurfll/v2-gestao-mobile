using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>O que na web é a dica (<c>title</c>) de um cartão abre ao tocar.</summary>
internal static class Indicadores
{
    public static IndicadorViewModel Criar(
        string rotulo, string valor, string contexto, Tom tom = Tom.Normal, string? explicacao = null) =>
        new(rotulo, valor, contexto, tom, explicacao is null ? null : new Detalhe(rotulo, [], explicacao));
}
