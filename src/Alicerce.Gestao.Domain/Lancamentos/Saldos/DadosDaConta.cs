namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <summary>O que se digita no cadastro de uma conta bancária.</summary>
public sealed record DadosDaConta(string Empresa, string Banco, string Descricao, string? Gerente, bool Ativa = true)
{
    public static IReadOnlyList<string> Empresas { get; } = ["Alicerce", "V2 Engenharia"];

    public bool Valida => Banco.Trim().Length >= 2 && Descricao.Trim().Length >= 1;
}
