using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

public static class TextosDaFicha
{
    public static string Identificacao(FichaDoBeneficiario f)
    {
        var documento = f.Chave.Length > 0 && f.Chave.All(char.IsAsciiDigit)
            ? (f.Chave.Length == 8 ? "CNPJ raiz " : "CPF ") + f.Chave
            : "sem documento";
        var outros = f.Cadastro is { OutrosNomes.Count: > 0 } c ? " · nomes no ERP: " + string.Join(" / ", c.OutrosNomes) : string.Empty;
        return documento + outros + (f.Pagamentos > 0 ? " · " + TiposDeDespesa.Nome(f.Tipo) : string.Empty);
    }

    public static IReadOnlyList<(string Rotulo, string Valor, string Contexto)> Quadros(FichaDoBeneficiario f) =>
    [
        ("Pago · " + f.Periodo.Rotulo, Moeda.Compacto(f.Pago),
            f.PagoAntes is { } antes
                ? antes != 0 ? $"{TextosDoFluxo.Sinal((f.Pago / antes) - 1)} vs {Moeda.Compacto(antes)}" : "nada no ano anterior"
                : string.Empty),
        ("Desde jan/25", Moeda.Compacto(f.Desde), $"{f.Pagamentos} pagamentos"),
        ("Ticket médio", Moeda.Compacto(f.TicketMedio), $"{f.PagamentosNoPeriodo} pagamentos no período"),
        ("Último pagamento", f.Ultimo is { } u ? Formato.Data(u) : "—", EmAberto(f)),
    ];

    public static string EmAberto(FichaDoBeneficiario f) => f.Cadastro is { EmAberto: not 0 } c
        ? $"em aberto {Moeda.Compacto(c.EmAberto)}" + (c.Vencido != 0 ? $" (vencido {Moeda.Compacto(c.Vencido)})" : string.Empty)
        : "nada em aberto";
}
