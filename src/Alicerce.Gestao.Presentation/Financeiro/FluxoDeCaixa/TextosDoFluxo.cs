using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>Os textos dos cartões e dos gráficos, iguais aos da web (frontend/src/paginas/fluxo/desenho.ts).</summary>
public sealed class TextosDoFluxo(AnaliseDoFluxo analise)
{
    private static readonly string[] NomesDosMeses =
        ["jan", "fev", "mar", "abr", "mai", "jun", "jul", "ago", "set", "out", "nov", "dez"];

    private EstadoDoFluxo Estado => analise.Estado;

    private bool Filtrada => Estado.FiltroDeDespesa;

    private static string Comp(decimal valor) => Moeda.Compacto(valor);

    private static string ComSinal(decimal valor) => (valor < 0 ? "−" : string.Empty) + Comp(Math.Abs(valor));

    public static string Sinal(decimal razao) => (razao >= 0 ? "+" : string.Empty) + Texto.Porcento(razao);

    public static string NomeDoMes(int mes) => NomesDosMeses[mes - 1];

    public string Manchete
    {
        get
        {
            var t = analise.Totais(analise.Periodo);
            if (Filtrada)
            {
                var antes = analise.Anterior is { } a ? analise.Totais(a).Saidas : 0;
                return $"Saídas filtradas · {analise.Periodo.Rotulo}: {Comp(t.Saidas)}"
                    + (antes != 0 ? $" ({Sinal((t.Saidas / antes) - 1)} vs {analise.Anterior!.De.Year})" : string.Empty);
            }

            return $"{analise.Periodo.Rotulo}: entrou {Comp(t.Entradas)}, saiu {Comp(t.Saidas)} → "
                + (t.Resultado < 0 ? "−" : "+") + Comp(Math.Abs(t.Resultado));
        }
    }

    public IReadOnlyList<IndicadorViewModel> Indicadores()
    {
        var t = analise.Totais(analise.Periodo);
        var a = analise.Anterior is { } anterior ? analise.Totais(anterior) : null;
        var ano = analise.Anterior?.De.Year.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        const string indisponivel = "filtro de despesa ativo";
        string Comparacao(decimal atual, decimal? antes) =>
            antes is null or 0
                ? analise.Anterior is null ? "sem ano anterior na base" : "sem valor no ano anterior"
                : $"{Sinal((atual / antes.Value) - 1)} vs {ano} ({Comp(antes.Value)})";
        bool Subiu(decimal atual, decimal? antes) => antes is { } v && v != 0 && (atual / v) - 1 > 0.1m;
        bool Caiu(decimal atual, decimal? antes) => antes is { } v && v != 0 && (atual / v) - 1 < -0.1m;
        var porCem = t.Saidas != 0 ? Math.Floor((t.Entradas / t.Saidas * 100) + 0.5m) : 0;
        return
        [
            new("Entradas", Filtrada ? "—" : Comp(t.Entradas),
                Filtrada ? indisponivel
                    : $"{Comparacao(t.Entradas, a?.Entradas)} · {(t.Entradas != 0 ? Texto.Porcento(t.RecebimentoDeObras / t.Entradas) : "0%")} recebimento de obras"
                        + (t.Captacao != 0 ? $" · {Comp(t.Captacao)} de empréstimos" : string.Empty),
                !Filtrada && Caiu(t.Entradas, a?.Entradas) ? Tom.Aviso : Tom.Normal, null),
            new(Filtrada ? "Saídas filtradas" : "Saídas", Comp(t.Saidas), Comparacao(t.Saidas, a?.Saidas),
                Subiu(t.Saidas, a?.Saidas) ? Tom.Aviso : Tom.Normal, null),
            new("Resultado de caixa", Filtrada ? "—" : ComSinal(t.Resultado),
                Filtrada ? indisponivel
                    : (t.Entradas != 0 ? Sinal(t.Resultado / t.Entradas) + " das entradas" : string.Empty)
                        + (a is null ? string.Empty : $" · {ano}: {ComSinal(a.Resultado)}"),
                !Filtrada && t.Resultado < 0 ? Tom.Alerta : Tom.Normal, null),
            new("Geração operacional", Filtrada ? "—" : ComSinal(t.GeracaoOperacional),
                Filtrada ? indisponivel
                    : (t.RecebimentoDeObras != 0 ? Texto.Porcento(t.GeracaoOperacional / t.RecebimentoDeObras) : string.Empty)
                        + " dos recebimentos de obras"
                        + (a is null ? string.Empty
                            : $" · {ano}: {ComSinal(a.GeracaoOperacional)} ({(a.RecebimentoDeObras != 0 ? Texto.Porcento(a.GeracaoOperacional / a.RecebimentoDeObras) : string.Empty)})"),
                !Filtrada && t.GeracaoOperacional < 0 ? Tom.Alerta : Tom.Normal,
                new("Geração operacional", [],
                    "Recebimentos de obras menos as saídas operacionais (sem dívida, investimentos e retirada de sócios).")),
            new("Cobertura", Filtrada ? "—" : Texto.Porcento(t.Saidas != 0 ? t.Entradas / t.Saidas : 0),
                Filtrada ? indisponivel
                    : $"a cada R$ 100 pagos entraram R$ {porCem.ToString("0", CultureInfo.InvariantCulture)}"
                        + (a is null || a.Saidas == 0 ? string.Empty : $" · {ano}: {Texto.Porcento(a.Entradas / a.Saidas)}"),
                Tom.Normal, null),
        ];
    }

    public string TituloDoMensal => Filtrada ? "Saídas filtradas por mês" : "Entradas × saídas por mês";

    public string TituloDoAcumulado => Filtrada ? "Saídas filtradas acumuladas no ano" : "Resultado acumulado no ano";

    public Detalhe DetalheDoMes(MesDoFluxo mes)
    {
        var linhas = new List<LinhaDeDetalhe>();
        if (!Filtrada)
        {
            linhas.Add(new("Entradas", Texto.Reais(mes.Entradas), CoresDoFluxo.EntrouMais));
        }

        linhas.Add(new("Saídas", Texto.Reais(mes.Saidas)));
        linhas.AddRange(BlocosDeSaida.Todos.Where(b => mes.PorBloco[(int)b] != 0).Select(b => new LinhaDeDetalhe(
            "  " + BlocosDeSaida.Nome(b).ToLowerInvariant(), Texto.Reais(mes.PorBloco[(int)b]), CoresDoFluxo.Do(b))));
        if (!Filtrada)
        {
            linhas.Add(new(
                mes.Resultado >= 0 ? "Entrou a mais" : "Saiu a mais", Texto.Reais(Math.Abs(mes.Resultado)),
                mes.Resultado >= 0 ? CoresDoFluxo.EntrouMais : CoresDoFluxo.SaiuMais));
            if (mes.Anterior is { } anterior)
            {
                linhas.Add(new("Mesmo mês do ano anterior", Texto.Reais(anterior.Resultado)));
            }
        }

        var corrente = mes.Mes == analise.Modelo.MesCorrente ? $" (até {Formatos.Dia(analise.Modelo.Hoje)})" : string.Empty;
        return new(Texto.Mes(mes.Mes) + corrente, linhas);
    }

    public Detalhe DetalheDoAcumulado(AcumuladoNoAno acumulado, int indice)
    {
        var linhas = new List<LinhaDeDetalhe>();
        if (indice < acumulado.Atual.Count)
        {
            linhas.Add(new(acumulado.Ano.ToString(CultureInfo.InvariantCulture), Texto.Reais(acumulado.Atual[indice]), CoresDoFluxo.AnoAtual));
        }

        if (indice < acumulado.Anterior.Count)
        {
            linhas.Add(new(
                (acumulado.Ano - 1).ToString(CultureInfo.InvariantCulture), Texto.Reais(acumulado.Anterior[indice]),
                CoresDoFluxo.AnoAnterior));
        }

        return new(NomesDosMeses[indice] + " · acumulado" + (Estado.AcumuladoOperacional ? " operacional" : string.Empty), linhas);
    }
}
