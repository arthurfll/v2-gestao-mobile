using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>Na Econômica a receita é o medido e o gasto é o custo; na Financeira, recebido e pago.</summary>
public sealed record NomesDaAnalise(string Receita, string Custo, string Tipo)
{
    public string ReceitaNoTexto => Receita.ToLowerInvariant();

    public string CustoNoTexto => Custo.ToLowerInvariant();

    public static NomesDaAnalise De(TipoDeAnalise tipo) => tipo == TipoDeAnalise.Economica
        ? new("Medido", "Custo", "Econômica")
        : new("Recebido", "Pago", "Financeira");
}
