using System.Globalization;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>
/// A conta que o servidor faz (backend/app/retencao.py, aba "Cálculo Imposto retido"). Existe só para o modo
/// simulado: o app nunca calcula retenção. Os componentes são arredondados ao centavo; o total vem da soma sem
/// arredondar, como na planilha.
/// </summary>
public static class RetencaoSimulada
{
    public static IReadOnlyList<TipoDeServico> Tipos { get; } =
    [
        new(1, "Aquisição", 0), new(2, "Terraplenagem", 15), new(3, "Drenagem", 50), new(4, "Pavimentação asfáltica", 10),
        new(5, "Serviços com equipamentos, exceto manuais", 35), new(6, "Prestação de serviços", 50),
        new(7, "Serviços com equipamentos manuais", 100), new(8, "Obras de arte especiais", 45),
    ];

    public static CalculoDeRetencao Calcular(
        RegimeDeRetencao regime, decimal valor, decimal? pct = null, decimal aliqIss = 5, decimal aliqInss = 11,
        decimal aliqIr = 1.2m, IReadOnlyList<ParcelaDeServico>? composicao = null, decimal? informado = null)
    {
        var erros = new List<string>();
        decimal? baseInss = null, iss = null, inss = null, ir = null, retencao = null;
        if (regime == RegimeDeRetencao.PercentualFixo)
        {
            if (pct is null)
            {
                return Falhou("Obra sem percentual de retenção definido.");
            }

            retencao = Centavos(valor * pct.Value / 100);
        }
        else if (regime == RegimeDeRetencao.Informado)
        {
            if (informado is null)
            {
                return Falhou("Informe o valor retido.");
            }

            retencao = Centavos(informado.Value);
        }
        else
        {
            var itens = (composicao ?? []).Where(i => i.Valor != 0).ToList();
            var soma = itens.Sum(i => i.Valor);
            if (Math.Abs(soma - valor) > 0.01m)
            {
                erros.Add($"A soma dos serviços (R$ {Ingles(soma)}) não bate com o valor da nota (R$ {Ingles(valor)}).");
            }

            var faltando = itens.Where(i => Tipos.All(t => t.Id != i.Tipo)).Select(i => i.Tipo).ToList();
            if (faltando.Count > 0)
            {
                erros.Add($"Tipo de serviço desconhecido: [{string.Join(", ", faltando)}]");
                return new(null, null, null, null, null, erros);
            }

            var baseExata = itens.Sum(i => i.Valor * Tipos.Single(t => t.Id == i.Tipo).Base / 100);
            decimal issExato = valor * aliqIss / 100, inssExato = baseExata * aliqInss / 100, irExato = valor * aliqIr / 100;
            (baseInss, iss, inss, ir) = (Centavos(baseExata), Centavos(issExato), Centavos(inssExato), Centavos(irExato));
            retencao = Centavos(issExato + inssExato + irExato);
        }

        if (retencao < 0 || retencao > valor)
        {
            erros.Add("Retenção fora do intervalo (negativa ou maior que o valor da nota).");
        }

        return new(baseInss, iss, inss, ir, retencao, erros);
    }

    private static CalculoDeRetencao Falhou(string erro) => new(null, null, null, null, null, [erro]);

    private static decimal Centavos(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    // A mensagem do servidor usa o formato do Python.
    private static string Ingles(decimal valor) => Centavos(valor).ToString("N2", CultureInfo.InvariantCulture);
}
