namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

public static class GruposDeTitulo
{
    public const string Emprestimos = "Emprestimos Bancarios";
    public const string Financiamentos = "Financiamentos";

    public static bool EDivida(string grupo) => grupo is Emprestimos or Financiamentos;

    /// <summary>Nome exibido: só os grupos de dívida são reescritos.</summary>
    public static string Nome(string grupo) => grupo == Emprestimos ? "Empréstimos" : grupo;
}
