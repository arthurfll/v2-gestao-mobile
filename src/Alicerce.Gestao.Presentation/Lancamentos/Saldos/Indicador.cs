using Alicerce.Gestao.Domain.Comum;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public sealed record Indicador(string Rotulo, string Valor, bool Negativo, string? Comparacao, bool Subiu, bool Caiu)
{
    public static Indicador Criar(string rotulo, decimal atual, decimal anterior, DateOnly? dataAnterior)
    {
        if (dataAnterior is not { } data)
        {
            return new(rotulo, Formato.Reais(atual), atual < 0, null, false, false);
        }

        var diferenca = atual - anterior;
        var igual = Math.Abs(diferenca) < 0.005m;
        var texto = igual
            ? $"igual a {Formato.Data(data)}"
            : $"{(diferenca > 0 ? "▲" : "▼")} {Formato.Reais(Math.Abs(diferenca))} vs {Formato.Data(data)}";
        return new(rotulo, Formato.Reais(atual), atual < 0, texto, !igual && diferenca > 0, !igual && diferenca < 0);
    }
}
