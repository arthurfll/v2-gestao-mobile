namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <param name="Valores">Nulo quando a conta ainda não foi lançada no dia (diferente de zero).</param>
public sealed record ContaDoDia(
    int Id, string Empresa, string Banco, string Descricao, string? Gerente, ValoresDeSaldo? Valores,
    ValoresDeSaldo? Anterior)
{
    public string Nome => $"{Banco} · {Descricao}";
}
