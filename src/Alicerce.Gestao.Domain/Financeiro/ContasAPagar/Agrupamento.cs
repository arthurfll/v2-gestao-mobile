using System.Globalization;
using System.Text.RegularExpressions;

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>
/// Agrupamento para exibição (22/10/2026), porte de <c>agruparTitulos</c>, <c>resumirGrupo</c> e
/// <c>resumirAgenda</c> (frontend/src/paginas/contaspagar/desenho.ts): só a MESMA identidade efetiva, no mesmo
/// ERP, na mesma empresa, no mesmo CNPJ/CPF do fornecedor e no mesmo vencimento. A identidade documental oficial
/// sempre tem prioridade; só quando ela não existe a linha usa a chave de obrigação como reserva.
/// </summary>
public static partial class Agrupamento
{
    public static IReadOnlyList<GrupoDeTitulos<T>> Agrupar<T>(IReadOnlyList<T> linhas)
        where T : ILinhaDeTitulo
    {
        var grupos = new List<(string Chave, string? Identidade, OrigemDaIdentidade? Origem, List<T> Linhas)>();
        var porChave = new Dictionary<(string, string, string, string, DateOnly), List<T>>();
        for (var i = 0; i < linhas.Count; i++)
        {
            var titulo = linhas[i].Titulo;
            if (Identidade(titulo) is not { } escopo)
            {
                grupos.Add(("avulso:" + i.ToString(CultureInfo.InvariantCulture), null, null, [linhas[i]]));
                continue;
            }

            var chave = (escopo.Identidade, titulo.Empresa.Trim(), titulo.Documento.Trim(), titulo.Erp, titulo.Vencimento);
            if (porChave.TryGetValue(chave, out var atual))
            {
                atual.Add(linhas[i]);
                continue;
            }

            List<T> novas = [linhas[i]];
            porChave[chave] = novas;
            grupos.Add((
                string.Join('|', escopo.Identidade, chave.Item2, chave.Item3, titulo.Erp,
                    titulo.Vencimento.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture)),
                escopo.Identidade, escopo.Origem, novas));
        }

        return [.. grupos.Select(g =>
        {
            var primeiro = g.Linhas[0].Titulo;
            return new GrupoDeTitulos<T>(
                g.Chave, g.Identidade, g.Origem, primeiro.Vencimento, primeiro.Erp,
                SomaEmCentavos(g.Linhas.Select(l => l.Titulo.Valor)) / 100, g.Linhas,
                Distintos(g.Linhas, t => t.Grupo), Distintos(g.Linhas, t => t.Subgrupo));
        })];
    }

    public static ResumoDeTitulos Resumir<T>(GrupoDeTitulos<T> grupo)
        where T : ILinhaDeTitulo
    {
        string Juntar(Func<Titulo, string> campo) => string.Join(" · ", Distintos(grupo.Linhas, t => campo(t).Trim()));

        return new(
            grupo.Chave, grupo.Identidade, grupo.Origem, grupo.Vencimento, grupo.Erp, grupo.Valor,
            Juntar(t => t.Fornecedor), Juntar(t => t.Documento), Juntar(t => t.Obra), Juntar(t => t.Grupo),
            Juntar(t => t.Subgrupo), Juntar(t => t.Numero), Juntar(t => t.Historico), Juntar(t => t.Empresa),
            grupo.Linhas.Count);
    }

    /// <summary>
    /// Faixa de valor e Busca decidem a OBRIGAÇÃO INTEIRA; Obra, Grupo, Subgrupo, Credor, Prioridade e ERP
    /// recortam o rateio (P4, 22/10/2026).
    /// </summary>
    /// <param name="passa">Os filtros de linha.</param>
    public static IReadOnlyList<ResumoDaAgenda<T>> ResumirAgenda<T>(
        IReadOnlyList<T> linhas, string busca, decimal? minimo, decimal? maximo, Func<T, bool> passa)
        where T : ILinhaDeTitulo
    {
        var procurado = busca.Trim().ToLowerInvariant();
        bool Casa(T linha)
        {
            var t = linha.Titulo;
            return $"{t.Numero} {t.Historico} {t.Documento} {t.Fornecedor}".ToLowerInvariant()
                .Contains(procurado, StringComparison.Ordinal);
        }

        var resumos = new List<ResumoDaAgenda<T>>();
        foreach (var grupo in Agrupar(linhas))
        {
            var total = Centavos(grupo.Valor);
            if ((minimo is { } min && total < Centavos(min)) || (maximo is { } max && total > Centavos(max))
                || (procurado.Length > 0 && !grupo.Linhas.Any(Casa)))
            {
                continue;
            }

            var filtradas = grupo.Linhas.Where(passa).ToList();
            if (filtradas.Count == 0)
            {
                continue;
            }

            var filtrado = SomaEmCentavos(filtradas.Select(l => l.Titulo.Valor));
            var resumo = Resumir(grupo with { Linhas = filtradas, Valor = filtrado / 100 });
            resumos.Add(new(resumo, total / 100, filtrado != total, grupo.Linhas.Count, filtradas));
        }

        return resumos;
    }

    /// <summary>Soma em centavos inteiros, arredondando cada valor como o <c>Math.round</c> do navegador.</summary>
    public static decimal SomaEmCentavos(IEnumerable<decimal> valores) => valores.Sum(Centavos);

    private static decimal Centavos(decimal valor) => Math.Floor((valor * 100) + 0.5m);

    private static List<string> Distintos<T>(IReadOnlyList<T> linhas, Func<Titulo, string> campo)
        where T : ILinhaDeTitulo =>
        [.. linhas.Select(l => campo(l.Titulo)).Where(t => t.Length > 0).Distinct(StringComparer.Ordinal)];

    private static (string Identidade, OrigemDaIdentidade Origem)? Identidade(Titulo titulo)
    {
        // Sem empresa ou sem CNPJ/CPF não há escopo agrupável.
        if (titulo.Empresa.Trim().Length == 0 || titulo.Documento.Trim().Length == 0)
        {
            return null;
        }

        var prefixo = titulo.Erp + ":";
        var oficial = titulo.ChaveDocumento;
        if (oficial.StartsWith(prefixo, StringComparison.Ordinal) && oficial[prefixo.Length..].Trim().Length > 0)
        {
            return (oficial, OrigemDaIdentidade.Documento);
        }

        // Cada ERP só aceita o seu namespace.
        var padrao = titulo.Erp switch
        {
            Erps.G90 => ChaveDoG90(),
            Erps.Informakon => ChaveDoInformakon(),
            _ => null,
        };
        return padrao?.IsMatch(titulo.ChaveObrigacao) == true ? (titulo.ChaveObrigacao, OrigemDaIdentidade.Obrigacao) : null;
    }

    [GeneratedRegex(@"^G90T:[^:]+:[0-9]+:[0-9]+\z")]
    private static partial Regex ChaveDoG90();

    // Reserva do Informakon (23/11/2026): o servidor só a manda quando a ChaveDocumento veio vazia; sem ela, as
    // partes de um título rateado (ex.: nº 6568) saíam em dois registros.
    [GeneratedRegex(@"^IKN:[^:]+:[0-9]+:\S(.*\S)?\z")]
    private static partial Regex ChaveDoInformakon();
}
