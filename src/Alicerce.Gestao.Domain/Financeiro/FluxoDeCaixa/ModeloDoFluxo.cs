namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

/// <summary>Os dados de uma resposta e o que não depende de filtro.</summary>
public sealed class ModeloDoFluxo(DadosDoFluxo dados)
{
    /// <summary>Corte da base (decisão do Paulo).</summary>
    public static readonly DateOnly Inicio = new(2025, 1, 1);

    public DadosDoFluxo Dados => dados;

    public DateOnly Hoje => dados.Hoje;

    public DateOnly MesCorrente => new(Hoje.Year, Hoje.Month, 1);

    public IReadOnlyList<int> Anos { get; } = [.. Enumerable.Range(Inicio.Year, Math.Max(1, dados.Hoje.Year - Inicio.Year + 1))];

    /// <summary>Todos os meses de jan/25 até o corrente.</summary>
    public IEnumerable<DateOnly> Meses()
    {
        for (var mes = Inicio; mes <= MesCorrente; mes = mes.AddMonths(1))
        {
            yield return mes;
        }
    }

    public string Nome(string beneficiario) =>
        dados.Beneficiarios.TryGetValue(beneficiario, out var b) && b.Nome.Length > 0 ? b.Nome
        : beneficiario.StartsWith("N:", StringComparison.Ordinal) ? beneficiario[2..]
        : beneficiario;

    /// <summary>Por nome (qualquer dos escritos nos ERPs) ou pelos dígitos do CNPJ/CPF.</summary>
    public IReadOnlyList<string> Procurar(string texto)
    {
        var t = texto.Trim();
        if (t.Length < 2)
        {
            return [];
        }

        var digitos = new string([.. t.Where(char.IsAsciiDigit)]);
        return
        [
            .. dados.Beneficiarios
                .Where(b => Nome(b.Key).Contains(t, StringComparison.OrdinalIgnoreCase)
                    || b.Value.OutrosNomes.Any(n => n.Contains(t, StringComparison.OrdinalIgnoreCase))
                    || (digitos.Length >= 8 && (digitos.StartsWith(b.Key, StringComparison.Ordinal) || b.Key == digitos)))
                .Select(b => b.Key)
                .OrderBy(Nome, StringComparer.OrdinalIgnoreCase),
        ];
    }

    /// <summary>A mesma data um ano antes; 29/02 vira 28/02.</summary>
    public static DateOnly AnoAnterior(DateOnly data) => data.AddYears(-1);

    public static DateOnly UltimoDia(DateOnly mes) => new(mes.Year, mes.Month, DateTime.DaysInMonth(mes.Year, mes.Month));
}
