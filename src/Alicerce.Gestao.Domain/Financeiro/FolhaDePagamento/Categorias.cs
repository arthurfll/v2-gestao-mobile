using System.Globalization;
using System.Text;

namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Camadas aprovadas em 24/09/2026 (frontend/src/paginas/folha/desenho.ts).</summary>
public static class Categorias
{
    public const string SalarioDeObra = "F_SAL_OBRA";
    public const string Terceirizado = "TERCEIRIZADO";
    public const string SalarioDoEscritorio = "F_SAL_ADM";
    public const string DecimoEFerias = "F_13_FERIAS";
    public const string Plr = "PLR";
    public const string Rescisao = "F_RESCISAO";
    public const string Inss = "E_INSS";
    public const string Fgts = "E_FGTS";
    public const string ProcessoTrabalhista = "PROC_TRAB";
    public const string DepositoRecursal = "DEP_RECURSAL";
    public const string Parcelamento = "PARCEL_RFB";
    public const string Equipamentos = "FROTA";
    public const string Retirada = "RETIRADA";
    public const string Recebido = "RECEBIDO";
    public const string Beneficios = "BENEF";
    public const string DespesaDoEscritorio = "ADM_OUTRAS";
    public const string GastoUnico = "ADM_UNICO";

    public const string LocalEscritorio = "ADM";
    public const string LocalObra = "OBRA";
    public const string LocalEquipamentos = "EQUIP";
    public const string LocalManutencao = "MANUT";

    public const string GrupoEscritorio = "Escritório";

    public static IReadOnlyList<string> Folha { get; } =
        [SalarioDeObra, Terceirizado, SalarioDoEscritorio, DecimoEFerias, Plr, Rescisao, Inss, Fgts];

    public static IReadOnlyList<string> Salarios { get; } = [SalarioDeObra, Terceirizado, SalarioDoEscritorio];

    // Estrutura administrativa (regra do especialista, 24/09): centros do escritório + Equipamentos, sem dívida,
    // investimento, impostos sobre receita, parcelamento, processos e CAP de obra; INSS lançado na Matriz rateado
    // pela folha do escritório.
    public static IReadOnlyList<string> DoEscritorio { get; } =
        [SalarioDoEscritorio, DecimoEFerias, Rescisao, Fgts, Beneficios, DespesaDoEscritorio, Plr, GastoUnico];

    public static IReadOnlyList<string> Locais { get; } = [LocalEscritorio, LocalObra, LocalEquipamentos, LocalManutencao];

    private static readonly HashSet<string> CentrosDoEscritorio =
        new(StringComparer.Ordinal) { "Matriz", "Escritório Central", "Importação de Eventos Contábeis" };

    public static bool CentroDoEscritorio(string centro) => CentrosDoEscritorio.Contains(centro);

    public static string LocalDoCentro(string centro) => CentrosDoEscritorio.Contains(centro) ? LocalEscritorio
        : SemAcentos(centro) == "equipamentos" ? LocalEquipamentos
        : SemAcentos(centro) == "manutencao de obras" ? LocalManutencao
        : LocalObra;

    public static string Nome(string categoria) => categoria switch
    {
        SalarioDeObra => "Salário de obra",
        Terceirizado => "Terceirizado",
        SalarioDoEscritorio => "Salário do escritório",
        DecimoEFerias => "13º e férias",
        Plr => "PLR",
        Rescisao => "Rescisão",
        Inss => "INSS",
        Fgts => "FGTS",
        Beneficios => "Benefícios",
        DespesaDoEscritorio => "Despesa do escritório",
        GastoUnico => "Gasto único (reforma/móveis)",
        ProcessoTrabalhista => "Processo trabalhista",
        DepositoRecursal => "Depósito recursal",
        Parcelamento => "Parcelamento RFB",
        Equipamentos => "Equipamentos",
        Retirada => "Retirada de sócios",
        _ => categoria,
    };

    public static string NomeDoLocal(string local) => local switch
    {
        LocalObra => "Obras",
        LocalEscritorio => "Escritório e Matriz",
        LocalEquipamentos => "Equipamentos",
        LocalManutencao => "Manutenção de obras",
        _ => local,
    };

    private static string SemAcentos(string texto) => string.Concat(texto.Normalize(NormalizationForm.FormKD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)).ToLowerInvariant();
}
