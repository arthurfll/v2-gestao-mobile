using System.Globalization;
using System.Text.RegularExpressions;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>As frases da tela, iguais às de frontend/src/paginas/tesouraria/desenho.ts.</summary>
public static partial class TextosDaTesouraria
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    public static string DiaEMes(DateOnly data) => data.ToString("dd'/'MM", CultureInfo.InvariantCulture);

    public static string Milhoes(decimal valor) => valor.ToString("#,##0.###", Cultura);

    public static string Premissas(Premissas premissas) =>
        $"gasto médio de {premissas.Base} meses (sem empréstimos) · medição de R$ {Milhoes(premissas.Medicao)} mi/mês · atrasados "
        + (premissas.Atrasados == PagamentoDeAtrasados.Nenhum
            ? "continuam rolando"
            : (premissas.Atrasados == PagamentoDeAtrasados.MaisDeTrintaDias ? "com mais de 30 dias" : "todos")
                + $" pagos em {premissas.Semanas} semana(s)");

    public static string Premissas(SimulacaoDeCaixa simulacao) => Premissas(simulacao.Premissas)
        + (simulacao.Fins.Count == 0
            ? string.Empty
            : " · simulando o término de " + string.Join(", ", simulacao.Fins.Select(f => $"{f.Obra} em {Formato.Data(f.Data)}")));

    public static string NomeDoCenario(SimulacaoDeCaixa simulacao) => simulacao.Cenario?.Nome ?? "personalizado";

    /// <summary>Quanto falta no pior momento, já usando todo o limite livre.</summary>
    public static decimal Falta(ProjecaoDeCaixa caixa, ProjecaoDasSemanas projecao) =>
        Math.Max(0, -(projecao.Menor + caixa.LimiteLivre));

    public static string Manchete(ProjecaoDeCaixa caixa, SimulacaoDeCaixa simulacao, ProjecaoDasSemanas cenario)
    {
        var falta = Falta(caixa, cenario);
        var nome = NomeDoCenario(simulacao).ToLower(Cultura);
        return falta != 0
            ? $"Faltam {Moeda.Compacto(falta, 1)} na semana de {DiaEMes(caixa.Janela[cenario.SemanaDoMenor].De)} mesmo usando todo o limite do banco (cenário {nome})."
            : $"O caixa cobre as próximas 13 semanas no cenário {nome}.";
    }

    /// <summary>Complemento do selo "SIMULAÇÃO"; nulo sem obra terminando.</summary>
    public static string? Terminos(SimulacaoDeCaixa simulacao) => simulacao.Fins.Count == 0
        ? null
        : " " + string.Join(", ", simulacao.Fins.Select(f => $"{SemConsorcio(f.Obra)} termina {DiaEMes(f.Data)}")) + " · ";

    public static string TituloDaProjecao(ProjecaoDeCaixa caixa, SimulacaoDeCaixa simulacao, ProjecaoDasSemanas cenario)
    {
        List<int> abaixo = [.. Enumerable.Range(0, ProjecaoDeCaixa.Semanas).Where(i => cenario.Saldo[i] < -caixa.LimiteLivre)];
        var pior = DiaEMes(caixa.Janela[cenario.SemanaDoMenor].De);
        var simulado = simulacao.Fins.Count > 0 ? " simulado" : string.Empty;
        return abaixo.Count > 0
            ? $"No cenário{simulado}, o caixa fica abaixo do limite de {DiaEMes(caixa.Janela[abaixo[0]].De)} a {DiaEMes(caixa.Janela[abaixo[^1]].De)}; pior semana {pior} ({Moeda.Compacto(cenario.Menor + caixa.LimiteLivre, 1)})"
            : $"No cenário{simulado}, o caixa não passa do limite nas 13 semanas; menor folga em {pior}";
    }

    public static string TituloDaCascata(ProjecaoDeCaixa caixa, SimulacaoDeCaixa simulacao, ProjecaoDasSemanas cenario)
    {
        static string Sobra(decimal v) => v >= 0 ? "sobram" : "faltam";
        var fim = cenario.Saldo[ProjecaoDeCaixa.Semanas - 1];
        var simulado = simulacao.Fins.Count > 0 ? " simulado" : string.Empty;
        return $"Em {DiaEMes(caixa.Fim)}: {Sobra(fim)} {Moeda.Compacto(Math.Abs(fim), 1)} no cenário{simulado}"
            + $" · pior semana {Sobra(cenario.Menor)} {Moeda.Compacto(Math.Abs(cenario.Menor), 1)} ({DiaEMes(caixa.Janela[cenario.SemanaDoMenor].De)}) · sem contar o limite do banco";
    }

    public static string ContextoDoPiorMomento(
        ProjecaoDeCaixa caixa, SimulacaoDeCaixa simulacao, ProjecaoDasSemanas noErp, ProjecaoDasSemanas cenario,
        ProjecaoDasSemanas semSimular)
    {
        string Folga(ProjecaoDasSemanas x) => x.Menor + caixa.LimiteLivre < 0
            ? $"falta {Moeda.Compacto(-(x.Menor + caixa.LimiteLivre))}"
            : $"folga {Moeda.Compacto(x.Menor + caixa.LimiteLivre)}";
        var faltaNoErp = Falta(caixa, noErp);
        return (simulacao.Mexeu
                ? $"sem simular: {Folga(semSimular)} → simulado: {Folga(cenario)} (com o limite livre)"
                : $"semana de {DiaEMes(caixa.Janela[cenario.SemanaDoMenor].De)}")
            + $" · só com o que está no ERP: {(faltaNoErp != 0 ? "falta " + Moeda.Compacto(faltaNoErp) : "não falta")}";
    }

    public static string ExplicacaoDoPiorMomento(ProjecaoDeCaixa caixa) =>
        "Menor saldo das 13 semanas no cenário escolhido, já descontado o limite livre do banco. Inclui a estimativa do que ainda não foi lançado e das próximas medições. Toque na cascata para ver a conta."
        + $"\n\nSaídas futuras já no ERP: {Texto.Porcento(caixa.Cobertura)} do gasto normal de 13 semanas (sem dívida) está lançado; o resto entra pela média.";

    /// <summary>Nome de obra encurtado para a lista do estoque.</summary>
    public static string NomeCurtoNoEstoque(string nome)
    {
        var curto = Pavimentacao().Replace(nome, string.Empty, 1);
        return curto.Length > 34 ? curto[..33] + "…" : curto;
    }

    private static string SemConsorcio(string obra) =>
        obra.StartsWith("Consorcio ", StringComparison.Ordinal) ? obra["Consorcio ".Length..] : obra;

    [GeneratedRegex("^Pavimenta[çc][ãa]o (da |de )?(Rodovia )?(em )?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Pavimentacao();
}
